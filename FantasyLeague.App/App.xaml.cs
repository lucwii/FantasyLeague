using System;
using System.Windows;
using FantasyLeague.App.Services;
using FantasyLeague.App.Views;
using FantasyLeague.Core.Data;
using FantasyLeague.Core.Services;
using FantasyLeague.Core.ViewModels;

namespace FantasyLeague.App
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                BazaInicijalizator.Inicijalizuj();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Baza ne može da se otvori:\n" + ex.Message,
                                "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
                return;
            }

            PrikaziPrijavu();
        }

        private void PrikaziPrijavu()
        {
            var loginVm = new LoginViewModel(new AuthServis(), Sesija.Instance);
            var loginProzor = new LoginWindow { DataContext = loginVm };

            loginVm.PrijavaUspesna += () =>
            {
                OtvoriGlavniProzor();
                loginProzor.Close();
            };

            loginProzor.Show();
        }

        private void OtvoriGlavniProzor()
        {
            var igraciVm = new IgraciViewModel(new IgracServis(), new WpfDialogServis(), Sesija.Instance);
            igraciVm.Ucitaj();

            var prozor = new MainWindow { DataContext = igraciVm };
            MainWindow = prozor;
            prozor.Show();
        }
    }
}