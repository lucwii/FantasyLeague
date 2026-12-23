using System.Collections.Generic;
using System.Linq;
using FantasyLeague.Core.Data;
using FantasyLeague.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FantasyLeague.Core.Services
{
    public class TabelaServis : ITabelaServis
    {
        public Liga VratiPodrazumevanuLigu()
        {
            using var db = new FantasyDbContext();
            return db.Lige.AsNoTracking().OrderBy(l => l.Id).FirstOrDefault()
                ?? throw new ValidacijaException("U bazi ne postoji nijedna liga.");
        }

        public int BrojZavrsenihKola()
        {
            using var db = new FantasyDbContext();
            return db.Kola.Count(k => k.Zakljucano);
        }

        private static (List<Ucinak> ucinci, int? poslednjeKoloId) UcinciZavrsenihKola(FantasyDbContext db)
        {
            var kola = db.Kola.AsNoTracking()
                         .Where(k => k.Zakljucano)
                         .OrderBy(k => k.Broj)
                         .Select(k => k.Id)
                         .ToList();

            var ucinci = db.Ucinci.AsNoTracking()
                           .Where(u => kola.Contains(u.KoloId))
                           .ToList();

            int? poslednje = kola.Count == 0 ? (int?)null : kola[^1];
            return (ucinci, poslednje);
        }

        public List<RedTabele> VratiTabelu(int ligaId)
        {
            using var db = new FantasyDbContext();

            var liga = db.Lige.AsNoTracking().FirstOrDefault(l => l.Id == ligaId)
                ?? throw new ValidacijaException("Liga ne postoji.");

            var timovi = db.FantasyTimovi.AsNoTracking()
                           .Include(t => t.Korisnik)
                           .Include(t => t.Sastav).ThenInclude(s => s.Igrac)
                           .Where(t => t.LigaId == ligaId)
                           .ToList();

            var (ucinci, poslednje) = UcinciZavrsenihKola(db);

            var obracun = new ObracunBodova(FabrikaBodovanja.Napravi(liga.SistemBodovanja));
            return obracun.NapraviTabelu(timovi, ucinci, poslednje);
        }

        public List<StavkaBodova> VratiBodoveTima(int timId)
        {
            using var db = new FantasyDbContext();

            var tim = db.FantasyTimovi.AsNoTracking()
                        .Include(t => t.Liga)
                        .Include(t => t.Sastav).ThenInclude(s => s.Igrac)
                        .FirstOrDefault(t => t.Id == timId)
                ?? throw new ValidacijaException("Tim više ne postoji.");

            var (ucinci, _) = UcinciZavrsenihKola(db);

            var obracun = new ObracunBodova(FabrikaBodovanja.Napravi(tim.Liga!.SistemBodovanja));
            return obracun.BodoviPoIgracima(tim, ucinci);
        }

        public void PromeniSistemBodovanja(int ligaId, TipBodovanja tip)
        {
            using var db = new FantasyDbContext();
            var liga = db.Lige.Find(ligaId)
                ?? throw new ValidacijaException("Liga ne postoji.");

            liga.SistemBodovanja = tip;
            db.SaveChanges();
        }
    }
}