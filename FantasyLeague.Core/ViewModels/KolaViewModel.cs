using System;
using System.Collections.ObjectModel;
using System.Linq;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;

namespace FantasyLeague.Core.ViewModels
{
    public class KolaViewModel : BaseViewModel
    {
        private readonly IKoloServis _servis;
        private readonly IDialogServis _dialog;
        private readonly ISesija _sesija;

        public KolaViewModel(IKoloServis servis, IDialogServis dialog, ISesija sesija)
        {
            _servis = servis;
            _dialog = dialog;
            _sesija = sesija;

            DodajKoloCommand = new RelayCommand(_ => DodajKolo(), _ => _sesija.JeAdmin);
            ObrisiKoloCommand = new RelayCommand(_ => ObrisiKolo(), _ => _sesija.JeAdmin && IzabranoKolo != null);
            ZakljucajCommand = new RelayCommand(_ => PromeniZakljucano(), _ => _sesija.JeAdmin && IzabranoKolo != null);
            SacuvajUcinakCommand = new RelayCommand(_ => SacuvajUcinak(), _ => MozeDaMenjaUcinak);
        }

        public ObservableCollection<Kolo> Kola { get; } = new();

        private Kolo? _izabranoKolo;
        public Kolo? IzabranoKolo
        {
            get => _izabranoKolo;
            set
            {
                if (SetProperty(ref _izabranoKolo, value))
                {
                    UcitajUcinke();
                    OsveziStanje();
                }
            }
        }

        private int _brojNovogKola = 1;
        public int BrojNovogKola
        {
            get => _brojNovogKola;
            set => SetProperty(ref _brojNovogKola, value);
        }

        private DateTime _datumNovogKola = DateTime.Today;
        public DateTime DatumNovogKola
        {
            get => _datumNovogKola;
            set => SetProperty(ref _datumNovogKola, value);
        }


        private ObservableCollection<UcinakStavka> _ucinci = new();
        public ObservableCollection<UcinakStavka> Ucinci
        {
            get => _ucinci;
            private set => SetProperty(ref _ucinci, value);
        }

        public bool MozeDaMenjaUcinak =>
            _sesija.JeAdmin && IzabranoKolo != null && !IzabranoKolo.Zakljucano;

        public bool UcinakSamoZaCitanje => !MozeDaMenjaUcinak;

        public string TekstZakljucavanja =>
            IzabranoKolo?.Zakljucano == true ? "Otključaj kolo" : "Zaključaj kolo";

        public string StatusKola =>
            IzabranoKolo == null ? "Izaberi kolo sa leve strane ili dodaj novo."
            : IzabranoKolo.Zakljucano ? $"{IzabranoKolo.Broj}. kolo je zaključano. Učinak se ne može menjati."
            : $"{IzabranoKolo.Broj}. kolo: unesi učinak igrača i klikni Sačuvaj učinak.";

        public RelayCommand DodajKoloCommand { get; }
        public RelayCommand ObrisiKoloCommand { get; }
        public RelayCommand ZakljucajCommand { get; }
        public RelayCommand SacuvajUcinakCommand { get; }

        public override void Aktiviraj() => UcitajKola();

        private void UcitajKola(int? izaberiId = null)
        {
            Kola.Clear();
            foreach (var kolo in _servis.VratiSvaKola())
                Kola.Add(kolo);

            BrojNovogKola = Kola.Count == 0 ? 1 : Kola.Max(k => k.Broj) + 1;

            IzabranoKolo = Kola.FirstOrDefault(k => k.Id == izaberiId) ?? Kola.LastOrDefault();
        }

        private void UcitajUcinke()
        {
            Ucinci = IzabranoKolo == null
                ? new ObservableCollection<UcinakStavka>()
                : new ObservableCollection<UcinakStavka>(_servis.VratiUcinkeKola(IzabranoKolo.Id));
        }

        private void OsveziStanje()
        {
            OnPropertyChanged(nameof(MozeDaMenjaUcinak));
            OnPropertyChanged(nameof(UcinakSamoZaCitanje));
            OnPropertyChanged(nameof(TekstZakljucavanja));
            OnPropertyChanged(nameof(StatusKola));
            ObrisiKoloCommand.OsveziMozeLi();
            ZakljucajCommand.OsveziMozeLi();
            SacuvajUcinakCommand.OsveziMozeLi();
        }

        private void DodajKolo()
        {
            try
            {
                Kolo novo = _servis.DodajKolo(BrojNovogKola, DatumNovogKola);
                UcitajKola(novo.Id);
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri dodavanju kola.");
            }
        }

        private void ObrisiKolo()
        {
            if (IzabranoKolo == null) return;

            if (!_dialog.Potvrdi($"Brisanjem {IzabranoKolo.Broj}. kola briše se i sav uneti učinak za to kolo. Nastaviti?"))
                return;

            try
            {
                _servis.ObrisiKolo(IzabranoKolo.Id);
                UcitajKola();
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri brisanju kola.");
            }
        }

        private void PromeniZakljucano()
        {
            if (IzabranoKolo == null) return;

            try
            {
                int id = IzabranoKolo.Id;
                _servis.PostaviZakljucano(id, !IzabranoKolo.Zakljucano);
                UcitajKola(id);
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri zaključavanju kola.");
            }
        }

        private void SacuvajUcinak()
        {
            if (IzabranoKolo == null) return;

            try
            {
                _servis.SacuvajUcinke(IzabranoKolo.Id, Ucinci);
                _dialog.PrikaziInfo($"Učinak za {IzabranoKolo.Broj}. kolo je sačuvan.");
                UcitajUcinke();
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri čuvanju učinka.");
            }
        }
    }
}