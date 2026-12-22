using System.Collections.Generic;
using System.Linq;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;
using Microsoft.EntityFrameworkCore;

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

            if (!db.Lige.Any())
            {
                db.Lige.Add(new Liga
                {
                    Naziv = "Liga drugara",
                    Budzet = 100m,
                    SistemBodovanja = TipBodovanja.Klasicno
                });
                db.SaveChanges();
            }
        }

        private static List<Igrac> PocetniIgraci() => new()
        {
            new Igrac { Ime = "Marko",     Prezime = "Petrović",   Klub = "Partizan",      Pozicija = Pozicija.Golman,  Cena = 5.0m },
            new Igrac { Ime = "Stefan",    Prezime = "Lazić",      Klub = "Crvena zvezda", Pozicija = Pozicija.Golman,  Cena = 5.5m },
            new Igrac { Ime = "Bojan",     Prezime = "Nikolić",    Klub = "Radnički Niš",  Pozicija = Pozicija.Golman,  Cena = 4.5m },

            new Igrac { Ime = "Nemanja",   Prezime = "Kostić",     Klub = "Vojvodina",     Pozicija = Pozicija.Odbrana, Cena = 4.5m },
            new Igrac { Ime = "Ivan",      Prezime = "Đorđević",   Klub = "Crvena zvezda", Pozicija = Pozicija.Odbrana, Cena = 5.5m },
            new Igrac { Ime = "Uroš",      Prezime = "Simić",      Klub = "TSC",           Pozicija = Pozicija.Odbrana, Cena = 4.5m },
            new Igrac { Ime = "Lazar",     Prezime = "Pavlović",   Klub = "Partizan",      Pozicija = Pozicija.Odbrana, Cena = 5.0m },
            new Igrac { Ime = "Strahinja", Prezime = "Jovanović",  Klub = "Čukarički",     Pozicija = Pozicija.Odbrana, Cena = 4.5m },
            new Igrac { Ime = "Ognjen",    Prezime = "Mitrović",   Klub = "Novi Pazar",    Pozicija = Pozicija.Odbrana, Cena = 4.0m },
            new Igrac { Ime = "Andrija",   Prezime = "Tomić",      Klub = "Radnički Niš",  Pozicija = Pozicija.Odbrana, Cena = 4.0m },
            new Igrac { Ime = "Petar",     Prezime = "Savić",      Klub = "Vojvodina",     Pozicija = Pozicija.Odbrana, Cena = 5.0m },

            new Igrac { Ime = "Nikola",    Prezime = "Ilić",       Klub = "Partizan",      Pozicija = Pozicija.Vezni,   Cena = 7.0m },
            new Igrac { Ime = "Filip",     Prezime = "Marković",   Klub = "Crvena zvezda", Pozicija = Pozicija.Vezni,   Cena = 8.5m },
            new Igrac { Ime = "Aleksa",    Prezime = "Popović",    Klub = "Čukarički",     Pozicija = Pozicija.Vezni,   Cena = 6.0m },
            new Igrac { Ime = "Milan",     Prezime = "Đurić",      Klub = "TSC",           Pozicija = Pozicija.Vezni,   Cena = 6.5m },
            new Igrac { Ime = "Veljko",    Prezime = "Antić",      Klub = "Novi Pazar",    Pozicija = Pozicija.Vezni,   Cena = 5.5m },
            new Igrac { Ime = "Luka",      Prezime = "Vasić",      Klub = "Radnički Niš",  Pozicija = Pozicija.Vezni,   Cena = 5.0m },
            new Igrac { Ime = "Igor",      Prezime = "Stojanović", Klub = "Partizan",      Pozicija = Pozicija.Vezni,   Cena = 6.5m },
            new Igrac { Ime = "Sava",      Prezime = "Ristić",     Klub = "Vojvodina",     Pozicija = Pozicija.Vezni,   Cena = 6.0m },

            new Igrac { Ime = "Dušan",     Prezime = "Stanković",  Klub = "Crvena zvezda", Pozicija = Pozicija.Napad,   Cena = 9.5m },
            new Igrac { Ime = "Vuk",       Prezime = "Milić",      Klub = "Partizan",      Pozicija = Pozicija.Napad,   Cena = 8.0m },
            new Igrac { Ime = "Mihajlo",   Prezime = "Radić",      Klub = "Vojvodina",     Pozicija = Pozicija.Napad,   Cena = 7.0m },
            new Igrac { Ime = "Nenad",     Prezime = "Babić",      Klub = "TSC",           Pozicija = Pozicija.Napad,   Cena = 7.5m },
            new Igrac { Ime = "Ilija",     Prezime = "Gavrilović", Klub = "Čukarički",     Pozicija = Pozicija.Napad,   Cena = 6.5m },
        };
    }
}