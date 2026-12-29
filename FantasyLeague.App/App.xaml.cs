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
            var sesija = Sesija.Instance;

            var igraciVm = new IgraciViewModel(new IgracServis(), new WpfDialogServis(), sesija);
            var kolaVm = new KolaViewModel(new KoloServis(), new WpfDialogServis(), sesija);
            var mojTimVm = new MojTimViewModel(new TimServis(), new IgracServis(), new WpfDialogServis(), sesija);
            var tabelaVm = new TabelaViewModel(new TabelaServis(), new WpfDialogServis(), sesija,
                                               new PdfIzvestaj(), new WpfFajlDialogServis());
            var uvozVm = new UvozIzvozViewModel(new UvozIzvozServis(new IgracServis()), new WpfFajlDialogServis(), new WpfDialogServis());
            var mainVm = new MainViewModel(sesija, new PocetnaViewModel(sesija), igraciVm, mojTimVm, tabelaVm, kolaVm, uvozVm); 
            var prozor = new MainWindow { DataContext = mainVm };

            mainVm.OdjavaZatrazena += () =>
            {
                PrikaziPrijavu();
                prozor.Close();
            };

            MainWindow = prozor;
            prozor.Show();
        }
    }
}