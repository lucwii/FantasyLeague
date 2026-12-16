using System.Windows;
using FantasyLeague.Core.Services;

namespace FantasyLeague.App.Services
{
    public class WpfDialogServis : IDialogServis
    {
        public bool Potvrdi(string poruka) =>
            MessageBox.Show(poruka, "Potvrda", MessageBoxButton.YesNo, MessageBoxImage.Question)
                == MessageBoxResult.Yes;

        public void PrikaziGresku(string poruka) =>
            MessageBox.Show(poruka, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);

        public void PrikaziInfo(string poruka) =>
            MessageBox.Show(poruka, "Obaveštenje", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}