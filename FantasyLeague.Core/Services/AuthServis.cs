using System.Linq;
using FantasyLeague.Core.Data;
using FantasyLeague.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FantasyLeague.Core.Services
{
    public class AuthServis : IAuthServis
    {
        public Korisnik Prijava(string korisnickoIme, string lozinka)
        {
            using var db = new FantasyDbContext();
            string ime = korisnickoIme.Trim().ToLower();

            var korisnik = db.Korisnici.AsNoTracking()
                             .FirstOrDefault(k => k.KorisnickoIme.ToLower() == ime);

            if (korisnik == null || !LozinkaHasher.Proveri(lozinka, korisnik.LozinkaHash))
                throw new ValidacijaException("Pogrešno korisničko ime ili lozinka.");

            return korisnik;
        }

        public Korisnik Registracija(string korisnickoIme, string lozinka, string ponovljenaLozinka)
        {
            string ime = korisnickoIme.Trim();

            if (ime.Length < 3 || ime.Length > 50)
                throw new ValidacijaException("Korisničko ime mora imati između 3 i 50 znakova.");
            if (lozinka.Length < 6)
                throw new ValidacijaException("Lozinka mora imati najmanje 6 znakova.");
            if (lozinka != ponovljenaLozinka)
                throw new ValidacijaException("Lozinke se ne poklapaju.");

            using var db = new FantasyDbContext();
            string malo = ime.ToLower();
            if (db.Korisnici.Any(k => k.KorisnickoIme.ToLower() == malo))
                throw new ValidacijaException("Korisničko ime je zauzeto. Izaberi drugo.");

            var korisnik = new Korisnik
            {
                KorisnickoIme = ime,
                LozinkaHash = LozinkaHasher.Hesiraj(lozinka),
                Uloga = Uloga.Menadzer
            };

            db.Korisnici.Add(korisnik);
            db.SaveChanges();
            return korisnik;
        }
    }
}