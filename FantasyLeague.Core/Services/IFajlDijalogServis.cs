namespace FantasyLeague.Core.Services
{
    public interface IFajlDialogServis
    {
        string? IzaberiFajlZaUvoz();
        string? IzaberiFajlZaIzvoz(string predlozenoIme);
        string? IzaberiFajlZaPdf(string predlozenoIme);
    }
}