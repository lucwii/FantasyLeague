using FantasyLeague.Core.Services;

namespace FantasyLeague.Core.ViewModels
{
    public class PocetnaViewModel : BaseViewModel
    {
        private readonly ISesija _sesija;

        public PocetnaViewModel(ISesija sesija)
        {
            _sesija = sesija;
        }

        public string Pozdrav => $"Dobrodošao, {_sesija.TrenutniKorisnik?.KorisnickoIme}!";

        public string Opis => _sesija.JeAdmin
            ? "Kao administrator unosiš igrače, kola i učinak igrača i vodiš ligu."
            : "Kao menadžer praviš svoj tim, biraš kapitena i pratiš tabelu lige.";
    }
}