using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public class IgracPodaci
    {
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string Klub { get; set; } = string.Empty;
        public Pozicija Pozicija { get; set; }
        public decimal Cena { get; set; }

        public static IgracPodaci Iz(Igrac i) => new()
        {
            Ime = i.Ime,
            Prezime = i.Prezime,
            Klub = i.Klub,
            Pozicija = i.Pozicija,
            Cena = i.Cena
        };

        public Igrac UIgraca() => new()
        {
            Ime = Ime.Trim(),
            Prezime = Prezime.Trim(),
            Klub = Klub.Trim(),
            Pozicija = Pozicija,
            Cena = Cena
        };
    }
}