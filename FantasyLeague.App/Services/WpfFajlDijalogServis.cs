using FantasyLeague.Core.Services;
using Microsoft.Win32;

namespace FantasyLeague.App.Services
{
    public class WpfFajlDialogServis : IFajlDialogServis
    {
        private const string Formati = "JSON fajl (*.json)|*.json|XML fajl (*.xml)|*.xml";

        public string? IzaberiFajlZaUvoz()
        {
            var dijalog = new OpenFileDialog
            {
                Title = "Uvoz igrača",
                Filter = "Podržani fajlovi (*.json;*.xml)|*.json;*.xml|" + Formati
            };

            return dijalog.ShowDialog() == true ? dijalog.FileName : null;
        }

        public string? IzaberiFajlZaIzvoz(string predlozenoIme)
        {
            var dijalog = new SaveFileDialog
            {
                Title = "Izvoz igrača",
                Filter = Formati,
                FileName = predlozenoIme,
                DefaultExt = ".json",
                AddExtension = true
            };

            return dijalog.ShowDialog() == true ? dijalog.FileName : null;
        }

        public string? IzaberiFajlZaPdf(string predlozenoIme)
        {
            var dijalog = new SaveFileDialog
            {
                Title = "Čuvanje PDF izveštaja",
                Filter = "PDF dokument (*.pdf)|*.pdf",
                FileName = predlozenoIme,
                DefaultExt = ".pdf",
                AddExtension = true
            };

            return dijalog.ShowDialog() == true ? dijalog.FileName : null;
        }
    }
}