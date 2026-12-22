using System.Collections.Generic;
using System.Linq;
using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public static class PravilaSastava
    {
        public const int MaxIgraca = 11;
        public const int MaxIzIstogKluba = 3;

        public static readonly IReadOnlyDictionary<Pozicija, int> MaxPoPoziciji = new Dictionary<Pozicija, int>
        {
            { Pozicija.Golman, 1 },
            { Pozicija.Odbrana, 4 },
            { Pozicija.Vezni, 4 },
            { Pozicija.Napad, 2 },
        };

        public static void ProveriDodavanje(IReadOnlyCollection<Igrac> sastav, Igrac novi, decimal budzet)
        {
            if (sastav.Any(i => i.Id == novi.Id))
                throw new ValidacijaException($"{novi.PunoIme} je već u tvom timu.");

            if (sastav.Count >= MaxIgraca)
                throw new ValidacijaException($"Tim već ima {MaxIgraca} igrača. Ukloni nekog da bi dodao novog.");

            int naPoziciji = sastav.Count(i => i.Pozicija == novi.Pozicija);
            int maxNaPoziciji = MaxPoPoziciji[novi.Pozicija];
            if (naPoziciji >= maxNaPoziciji)
                throw new ValidacijaException($"Tim već ima najviše dozvoljenih igrača na poziciji {novi.Pozicija} ({maxNaPoziciji}).");

            int izKluba = sastav.Count(i => i.Klub == novi.Klub);
            if (izKluba >= MaxIzIstogKluba)
                throw new ValidacijaException($"Tim već ima {MaxIzIstogKluba} igrača iz kluba {novi.Klub}.");

            decimal preostalo = budzet - sastav.Sum(i => i.Cena);
            if (novi.Cena > preostalo)
                throw new ValidacijaException(
                    $"Nema dovoljno budžeta: {novi.PunoIme} košta {novi.Cena:0.0} M, a preostalo je {preostalo:0.0} M.");
        }
    }
}