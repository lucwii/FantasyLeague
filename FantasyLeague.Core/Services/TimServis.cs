using System.Linq;
using FantasyLeague.Core.Data;
using FantasyLeague.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FantasyLeague.Core.Services
{
    public class TimServis : ITimServis
    {
        public Liga VratiPodrazumevanuLigu()
        {
            using var db = new FantasyDbContext();
            return db.Lige.AsNoTracking().OrderBy(l => l.Id).FirstOrDefault()
                ?? throw new ValidacijaException("U bazi ne postoji nijedna liga.");
        }

        public FantasyTim? VratiTimKorisnika(int korisnikId, int ligaId)
        {
            using var db = new FantasyDbContext();
            return db.FantasyTimovi.AsNoTracking()
                     .Include(t => t.Sastav).ThenInclude(s => s.Igrac)
                     .FirstOrDefault(t => t.KorisnikId == korisnikId && t.LigaId == ligaId);
        }

        public FantasyTim NapraviTim(int korisnikId, int ligaId, string naziv)
        {
            var tim = new FantasyTim { KorisnikId = korisnikId, LigaId = ligaId, Naziv = naziv.Trim() };
            ModelValidator.Proveri(tim);

            using var db = new FantasyDbContext();

            if (db.FantasyTimovi.Any(t => t.KorisnikId == korisnikId && t.LigaId == ligaId))
                throw new ValidacijaException("Već imaš tim u ovoj ligi.");

            string malo = tim.Naziv.ToLower();
            if (db.FantasyTimovi.Any(t => t.LigaId == ligaId && t.Naziv.ToLower() == malo))
                throw new ValidacijaException($"Tim sa nazivom \"{tim.Naziv}\" već postoji u ligi. Izaberi drugi naziv.");

            db.FantasyTimovi.Add(tim);
            db.SaveChanges();
            return tim;
        }

        public void DodajIgraca(int timId, int igracId)
        {
            using var db = new FantasyDbContext();

            var tim = db.FantasyTimovi
                        .Include(t => t.Liga)
                        .Include(t => t.Sastav).ThenInclude(s => s.Igrac)
                        .FirstOrDefault(t => t.Id == timId)
                ?? throw new ValidacijaException("Tim više ne postoji.");

            var igrac = db.Igraci.Find(igracId)
                ?? throw new ValidacijaException("Igrač više ne postoji.");

            var trenutniIgraci = tim.Sastav.Select(s => s.Igrac!).ToList();
            PravilaSastava.ProveriDodavanje(trenutniIgraci, igrac, tim.Liga!.Budzet);

            db.SastavStavke.Add(new SastavStavka { FantasyTimId = timId, IgracId = igracId });
            db.SaveChanges();
        }

        public void UkloniIgraca(int timId, int igracId)
        {
            using var db = new FantasyDbContext();
            var stavka = db.SastavStavke.FirstOrDefault(s => s.FantasyTimId == timId && s.IgracId == igracId);
            if (stavka == null) return;

            db.SastavStavke.Remove(stavka);
            db.SaveChanges();
        }

        public void PostaviKapitena(int timId, int igracId)
        {
            using var db = new FantasyDbContext();
            var stavke = db.SastavStavke.Where(s => s.FantasyTimId == timId).ToList();

            if (!stavke.Any(s => s.IgracId == igracId))
                throw new ValidacijaException("Kapiten mora biti igrač iz tvog tima.");

            foreach (var s in stavke)
                s.JeKapiten = s.IgracId == igracId;

            db.SaveChanges();
        }
    }
}