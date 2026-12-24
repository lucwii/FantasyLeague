using System;
using System.Collections.ObjectModel;
using System.IO;
using FantasyLeague.Core.Services;

namespace FantasyLeague.Core.ViewModels
{
    public class UvozIzvozViewModel : BaseViewModel
    {
        private readonly IUvozIzvozServis _servis;
        private readonly IFajlDialogServis _fajlDialog;
        private readonly IDialogServis _dialog;

        public UvozIzvozViewModel(IUvozIzvozServis servis, IFajlDialogServis fajlDialog, IDialogServis dialog)
        {
            _servis = servis;
            _fajlDialog = fajlDialog;
            _dialog = dialog;

            IzveziCommand = new RelayCommand(_ => Izvezi());
            UveziCommand = new RelayCommand(_ => Uvezi());
        }

        private string _status = "Izaberi akciju. Format (JSON ili XML) se bira po ekstenziji fajla.";
        public string Status
        {
            get => _status;
            private set => SetProperty(ref _status, value);
        }

        private ObservableCollection<string> _greske = new();
        public ObservableCollection<string> Greske
        {
            get => _greske;
            private set
            {
                if (SetProperty(ref _greske, value))
                    OnPropertyChanged(nameof(ImaGresaka));
            }
        }

        public bool ImaGresaka => Greske.Count > 0;

        public RelayCommand IzveziCommand { get; }
        public RelayCommand UveziCommand { get; }

        private void Izvezi()
        {
            var putanja = _fajlDialog.IzaberiFajlZaIzvoz("igraci");
            if (putanja == null) return; 

            try
            {
                int broj = _servis.Izvezi(putanja);
                Greske = new ObservableCollection<string>();
                Status = $"Izvezeno {broj} igrača u fajl {Path.GetFileName(putanja)}.";
                _dialog.PrikaziInfo(Status);
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                _dialog.PrikaziGresku("Fajl ne može da se sačuva. Proveri da nije otvoren u drugom programu i da imaš pravo upisa u taj folder.");
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri izvozu igrača.");
            }
        }

        private void Uvezi()
        {
            var putanja = _fajlDialog.IzaberiFajlZaUvoz();
            if (putanja == null) return;

            try
            {
                var rezultat = _servis.Uvezi(putanja);
                Greske = new ObservableCollection<string>(rezultat.Greske);
                Status = $"Uvoz iz {Path.GetFileName(putanja)} – {rezultat.Sazetak}";
                _dialog.PrikaziInfo(Status);
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                _dialog.PrikaziGresku("Fajl ne može da se pročita. Proveri da postoji i da nije otvoren u drugom programu.");
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri uvozu igrača.");
            }
        }
    }
}