using System.Collections.Generic;
using System.Linq;
using FantasyLeague.Core.Models;
using Microsoft.EntityFrameworkCore;
using FantasyLeague.Core.Services;

namespace FantasyLeague.Core.Data
{
    public static class BazaInicijalizator
    {
        public static void Inicijalizuj()
        {
            using var db = new FantasyDbContext();

            db.Database.Migrate();

            if (!db.Igraci.Any())
            {
                db.Igraci.AddRange(PocetniIgraci());
                db.SaveChanges();
            }

            if (!db.Korisnici.Any())
            {
                db.Korisnici.Add(new Korisnik
                {
                    KorisnickoIme = "admin",
                    LozinkaHash = LozinkaHasher.Hesiraj("admin123"),
                    Uloga = Uloga.Admin
                });
                db.SaveChanges();
            }
        }

        private static List<Igrac> PocetniIgraci() => new()
        {
            new Igrac { Ime = "Marko",   Prezime = "Petrović",  Klub = "Partizan",      Pozicija = Pozicija.Golman,  Cena = 5.0m },
            new Igrac { Ime = "Stefan",  Prezime = "Lazić",     Klub = "Crvena zvezda", Pozicija = Pozicija.Golman,  Cena = 5.5m },
            new Igrac { Ime = "Nemanja", Prezime = "Kostić",    Klub = "Vojvodina",     Pozicija = Pozicija.Odbrana, Cena = 4.5m },
            new Igrac { Ime = "Ivan",    Prezime = "Đorđević",  Klub = "Crvena zvezda", Pozicija = Pozicija.Odbrana, Cena = 5.5m },
            new Igrac { Ime = "Uroš",    Prezime = "Simić",     Klub = "TSC",           Pozicija = Pozicija.Odbrana, Cena = 4.5m },
            new Igrac { Ime = "Nikola",  Prezime = "Ilić",      Klub = "Partizan",      Pozicija = Pozicija.Vezni,   Cena = 7.0m },
            new Igrac { Ime = "Filip",   Prezime = "Marković",  Klub = "Crvena zvezda", Pozicija = Pozicija.Vezni,   Cena = 8.5m },
            new Igrac { Ime = "Aleksa",  Prezime = "Popović",   Klub = "Čukarički",     Pozicija = Pozicija.Vezni,   Cena = 6.0m },
            new Igrac { Ime = "Dušan",   Prezime = "Stanković", Klub = "Crvena zvezda", Pozicija = Pozicija.Napad,   Cena = 9.5m },
            new Igrac { Ime = "Vuk",     Prezime = "Milić",     Klub = "Partizan",      Pozicija = Pozicija.Napad,   Cena = 8.0m },
            new Igrac { Ime = "Mihajlo", Prezime = "Radić",     Klub = "Vojvodina",     Pozicija = Pozicija.Napad,   Cena = 7.0m },
        };
    }
}