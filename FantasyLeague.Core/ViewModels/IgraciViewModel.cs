using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;

namespace FantasyLeague.Core.ViewModels
{
    public class IgraciViewModel : BaseViewModel
    {
        private const string SvePozicije = "Sve pozicije";
        private readonly IIgracServis _servis;
        private readonly IDialogServis _dialog;
        private readonly ISesija _sesija;
        private List<Igrac> _sviIgraci = new();

        public IgraciViewModel(IIgracServis servis, IDialogServis dialog, ISesija sesija)
        {
            _servis = servis;
            _dialog = dialog;
            _sesija = sesija;

            NoviCommand = new RelayCommand(_ => OcistiFormu(), _ => MozeDaMenja);
            SacuvajCommand = new RelayCommand(_ => Sacuvaj(), _ => MozeDaMenja && FormaJePopunjena());
            ObrisiCommand = new RelayCommand(_ => Obrisi(), _ => MozeDaMenja && IzabraniIgrac != null);

            FilterOpcije = new List<string> { SvePozicije };
            FilterOpcije.AddRange(Enum.GetNames(typeof(Pozicija)));
        }

        public ObservableCollection<Igrac> Igraci { get; } = new();

        private Igrac? _izabraniIgrac;
        public Igrac? IzabraniIgrac
        {
            get => _izabraniIgrac;
            set
            {
                if (SetProperty(ref _izabraniIgrac, value))
                {
                    if (value != null) PopuniFormu(value);
                    ObrisiCommand.OsveziMozeLi();
                }
            }
        }

        public bool MozeDaMenja => _sesija.JeAdmin;

        public string PrijavljenKao =>
            _sesija.TrenutniKorisnik == null
                ? string.Empty
                : $"Prijavljen: {_sesija.TrenutniKorisnik.KorisnickoIme} ({_sesija.TrenutniKorisnik.Uloga})";

        private string _pretraga = string.Empty;
        public string Pretraga
        {
            get => _pretraga;
            set { if (SetProperty(ref _pretraga, value)) PrimeniFilter(); }
        }

        public List<string> FilterOpcije { get; }

        private string _izabraniFilter = SvePozicije;
        public string IzabraniFilter
        {
            get => _izabraniFilter;
            set { if (SetProperty(ref _izabraniFilter, value)) PrimeniFilter(); }
        }

        private int _formaId;

        private string _ime = string.Empty;
        public string Ime
        {
            get => _ime;
            set { if (SetProperty(ref _ime, value)) SacuvajCommand.OsveziMozeLi(); }
        }

        private string _prezime = string.Empty;
        public string Prezime
        {
            get => _prezime;
            set { if (SetProperty(ref _prezime, value)) SacuvajCommand.OsveziMozeLi(); }
        }

        private string _klub = string.Empty;
        public string Klub
        {
            get => _klub;
            set { if (SetProperty(ref _klub, value)) SacuvajCommand.OsveziMozeLi(); }
        }

        public Pozicija[] Pozicije { get; } = (Pozicija[])Enum.GetValues(typeof(Pozicija));

        private Pozicija _pozicija;
        public Pozicija Pozicija
        {
            get => _pozicija;
            set => SetProperty(ref _pozicija, value);
        }

        private decimal _cena = 5m;
        public decimal Cena
        {
            get => _cena;
            set => SetProperty(ref _cena, value);
        }

        public RelayCommand NoviCommand { get; }
        public RelayCommand SacuvajCommand { get; }
        public RelayCommand ObrisiCommand { get; }

        public override void Aktiviraj() => Ucitaj();

        public void Ucitaj()
        {
            _sviIgraci = _servis.VratiSve();
            PrimeniFilter();
        }

        private void PrimeniFilter()
        {
            IEnumerable<Igrac> rezultat = _sviIgraci;

            if (!string.IsNullOrWhiteSpace(Pretraga))
            {
                string t = Pretraga.Trim();
                rezultat = rezultat.Where(i =>
                    i.PunoIme.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                    i.Klub.Contains(t, StringComparison.OrdinalIgnoreCase));
            }

            if (IzabraniFilter != SvePozicije && Enum.TryParse(IzabraniFilter, out Pozicija p))
                rezultat = rezultat.Where(i => i.Pozicija == p);

            Igraci.Clear();
            foreach (var igrac in rezultat)
                Igraci.Add(igrac);
        }

        private bool FormaJePopunjena() =>
            !string.IsNullOrWhiteSpace(Ime) &&
            !string.IsNullOrWhiteSpace(Prezime) &&
            !string.IsNullOrWhiteSpace(Klub);

        private void PopuniFormu(Igrac igrac)
        {
            _formaId = igrac.Id;
            Ime = igrac.Ime;
            Prezime = igrac.Prezime;
            Klub = igrac.Klub;
            Pozicija = igrac.Pozicija;
            Cena = igrac.Cena;
        }

        private void OcistiFormu()
        {
            IzabraniIgrac = null;
            _formaId = 0;
            Ime = string.Empty;
            Prezime = string.Empty;
            Klub = string.Empty;
            Pozicija = Pozicija.Golman;
            Cena = 5m;
        }

        private void Sacuvaj()
        {
            var igrac = new Igrac
            {
                Id = _formaId,
                Ime = Ime.Trim(),
                Prezime = Prezime.Trim(),
                Klub = Klub.Trim(),
                Pozicija = Pozicija,
                Cena = Cena
            };

            try
            {
                if (_formaId == 0)
                    _servis.Dodaj(igrac);
                else
                    _servis.Izmeni(igrac);

                Ucitaj();
                OcistiFormu();
                _dialog.PrikaziInfo("Igrač je sačuvan.");
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri čuvanju. Pokušaj ponovo.");
            }
        }

        private void Obrisi()
        {
            if (IzabraniIgrac == null) return;

            if (!_dialog.Potvrdi($"Da li sigurno želiš da obrišeš igrača {IzabraniIgrac.PunoIme}?"))
                return;

            try
            {
                _servis.Obrisi(IzabraniIgrac.Id);
                Ucitaj();
                OcistiFormu();
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri brisanju. Pokušaj ponovo.");
            }
        }
    }
}