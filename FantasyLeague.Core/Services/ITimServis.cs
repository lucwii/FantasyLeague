using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public interface ITimServis
    {
        Liga VratiPodrazumevanuLigu();

        FantasyTim? VratiTimKorisnika(int korisnikId, int ligaId);

        FantasyTim NapraviTim(int korisnikId, int ligaId, string naziv);
        void DodajIgraca(int timId, int igracId);
        void UkloniIgraca(int timId, int igracId);
        void PostaviKapitena(int timId, int igracId);
    }
}