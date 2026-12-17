using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public interface IAuthServis
    {
        Korisnik Prijava(string korisnickoIme, string lozinka);

        Korisnik Registracija(string korisnickoIme, string lozinka, string ponovljenaLozinka);
    }
}