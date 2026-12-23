using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public interface ISistemBodovanja
    {
        string Naziv { get; }
        string Opis { get; }

        int Izracunaj(Ucinak ucinak, Pozicija pozicija);
    }

    public class KlasicnoBodovanje : ISistemBodovanja
    {
        public string Naziv => "Klasično";
        public string Opis => "Igrao: 1 (60+ min: 2) · gol: GK/ODB 6, VEZ 5, NAP 4 · asistencija 3 · " +
                              "čista mreža: GK/ODB 4, VEZ 1 · žuti −1 · crveni −3";

        public int Izracunaj(Ucinak u, Pozicija p)
        {
            if (u.Minuti == 0) return 0;

            int bodovi = u.Minuti >= 60 ? 2 : 1;

            bodovi += u.Golovi * p switch
            {
                Pozicija.Golman => 6,
                Pozicija.Odbrana => 6,
                Pozicija.Vezni => 5,
                _ => 4
            };

            bodovi += u.Asistencije * 3;

            if (u.CistaMreza && u.Minuti >= 60)
                bodovi += p switch
                {
                    Pozicija.Golman => 4,
                    Pozicija.Odbrana => 4,
                    Pozicija.Vezni => 1,
                    _ => 0
                };

            bodovi -= u.ZutiKartoni;
            if (u.CrveniKarton) bodovi -= 3;

            return bodovi;
        }
    }

    public class SamoGoloviBodovanje : ISistemBodovanja
    {
        public string Naziv => "Samo golovi";
        public string Opis => "Svaki gol donosi 1 bod, sve ostalo se ne računa.";

        public int Izracunaj(Ucinak u, Pozicija p) => u.Golovi;
    }

    public static class FabrikaBodovanja
    {
        public static ISistemBodovanja Napravi(TipBodovanja tip) => tip switch
        {
            TipBodovanja.SamoGolovi => new SamoGoloviBodovanje(),
            _ => new KlasicnoBodovanje()
        };
    }
}