namespace FantasyLeague.Core.Services
{
    public interface IDialogServis
    {
        bool Potvrdi(string poruka);
        void PrikaziGresku(string poruka);
        void PrikaziInfo(string poruka);
    }
}