using System.Collections.Generic;
using System.Linq;
using FantasyLeague.Core.Data;
using FantasyLeague.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FantasyLeague.Core.Services
{
    public class IgracServis : IIgracServis
    {
        public List<Igrac> VratiSve()
        {
            using var db = new FantasyDbContext();
            return db.Igraci.AsNoTracking()
                     .OrderBy(i => i.Prezime).ThenBy(i => i.Ime)
                     .ToList();
        }

        public void Dodaj(Igrac igrac)
        {
            ModelValidator.Proveri(igrac);

            using var db = new FantasyDbContext();
            db.Igraci.Add(igrac);
            db.SaveChanges();
        }

        public void Izmeni(Igrac igrac)
        {
            ModelValidator.Proveri(igrac);

            using var db = new FantasyDbContext();
            var postojeci = db.Igraci.Find(igrac.Id)
                ?? throw new ValidacijaException("Igrač više ne postoji u bazi.");

            postojeci.Ime = igrac.Ime;
            postojeci.Prezime = igrac.Prezime;
            postojeci.Klub = igrac.Klub;
            postojeci.Pozicija = igrac.Pozicija;
            postojeci.Cena = igrac.Cena;
            db.SaveChanges();
        }

        public void Obrisi(int id)
        {
            using var db = new FantasyDbContext();
            var igrac = db.Igraci.Find(id);
            if (igrac == null) return;

            bool imaUcinak = db.Ucinci.Any(u => u.IgracId == id);
            bool jeUTimu = db.SastavStavke.Any(s => s.IgracId == id);
            if (imaUcinak || jeUTimu)
                throw new ValidacijaException(
                    $"Igrač {igrac.PunoIme} ne može da se obriše jer je u nečijem timu ili ima zabeležen učinak.");

            db.Igraci.Remove(igrac);
            db.SaveChanges();
        }
    }
}