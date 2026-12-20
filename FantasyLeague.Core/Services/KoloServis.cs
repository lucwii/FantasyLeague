using System;
using System.Collections.Generic;
using System.Linq;
using FantasyLeague.Core.Data;
using FantasyLeague.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FantasyLeague.Core.Services
{
    public class KoloServis : IKoloServis
    {
        public List<Kolo> VratiSvaKola()
        {
            using var db = new FantasyDbContext();
            return db.Kola.AsNoTracking().OrderBy(k => k.Broj).ToList();
        }

        public Kolo DodajKolo(int broj, DateTime datum)
        {
            var kolo = new Kolo { Broj = broj, Datum = datum.Date };
            ModelValidator.Proveri(kolo);

            using var db = new FantasyDbContext();
            if (db.Kola.Any(k => k.Broj == broj))
                throw new ValidacijaException($"Kolo {broj} već postoji.");

            db.Kola.Add(kolo);
            db.SaveChanges();
            return kolo;
        }

        public void ObrisiKolo(int id)
        {
            using var db = new FantasyDbContext();
            var kolo = db.Kola.Find(id);
            if (kolo == null) return;

            if (kolo.Zakljucano)
                throw new ValidacijaException($"{kolo.Broj}. kolo je zaključano i ne može da se obriše. Prvo ga otključaj.");

            db.Kola.Remove(kolo);
            db.SaveChanges();
        }

        public void PostaviZakljucano(int koloId, bool zakljucano)
        {
            using var db = new FantasyDbContext();
            var kolo = db.Kola.Find(koloId)
                ?? throw new ValidacijaException("Kolo više ne postoji.");

            kolo.Zakljucano = zakljucano;
            db.SaveChanges();
        }

        public List<UcinakStavka> VratiUcinkeKola(int koloId)
        {
            using var db = new FantasyDbContext();
            var ucinci = db.Ucinci.AsNoTracking().Where(u => u.KoloId == koloId).ToList();
            var igraci = db.Igraci.AsNoTracking()
                           .OrderBy(i => i.Pozicija).ThenBy(i => i.Prezime)
                           .ToList();

            return igraci.Select(i =>
            {
                var u = ucinci.FirstOrDefault(x => x.IgracId == i.Id);
                return new UcinakStavka
                {
                    IgracId = i.Id,
                    Igrac = i.PunoIme,
                    Klub = i.Klub,
                    Pozicija = i.Pozicija,
                    Minuti = u?.Minuti ?? 0,
                    Golovi = u?.Golovi ?? 0,
                    Asistencije = u?.Asistencije ?? 0,
                    CistaMreza = u?.CistaMreza ?? false,
                    ZutiKartoni = u?.ZutiKartoni ?? 0,
                    CrveniKarton = u?.CrveniKarton ?? false
                };
            }).ToList();
        }

        public void SacuvajUcinke(int koloId, IEnumerable<UcinakStavka> stavke)
        {
            using var db = new FantasyDbContext();
            var kolo = db.Kola.Find(koloId)
                ?? throw new ValidacijaException("Kolo više ne postoji.");

            if (kolo.Zakljucano)
                throw new ValidacijaException($"{kolo.Broj}. kolo je zaključano i učinak ne može da se menja.");

            var postojeci = db.Ucinci.Where(u => u.KoloId == koloId).ToList();

            foreach (var s in stavke)
            {
                s.ProveriPravila();
                var ucinak = postojeci.FirstOrDefault(u => u.IgracId == s.IgracId);

                if (s.JePrazna)
                {
                    if (ucinak != null) db.Ucinci.Remove(ucinak);
                    continue;
                }

                if (ucinak == null)
                {
                    ucinak = new Ucinak { IgracId = s.IgracId, KoloId = koloId };
                    db.Ucinci.Add(ucinak);
                }

                ucinak.Minuti = s.Minuti;
                ucinak.Golovi = s.Golovi;
                ucinak.Asistencije = s.Asistencije;
                ucinak.CistaMreza = s.CistaMreza;
                ucinak.ZutiKartoni = s.ZutiKartoni;
                ucinak.CrveniKarton = s.CrveniKarton;

                try
                {
                    ModelValidator.Proveri(ucinak);
                }
                catch (ValidacijaException ex)
                {
                    throw new ValidacijaException($"{s.Igrac}: {ex.Message}");
                }
            }

            db.SaveChanges();
        }
    }
}