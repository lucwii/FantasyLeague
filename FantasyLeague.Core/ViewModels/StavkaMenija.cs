namespace FantasyLeague.Core.ViewModels
{
    public class StavkaMenija
    {
        public StavkaMenija(string naziv, BaseViewModel ekran)
        {
            Naziv = naziv;
            Ekran = ekran;
        }

        public string Naziv { get; }
        public BaseViewModel Ekran { get; }
    }
}