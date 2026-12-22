using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;

namespace FantasyLeague.Core.ViewModels
{
    public class MojTimViewModel : BaseViewModel
    {
        private const string SvePozicije = "Sve pozicije";

        private readonly ITimServis _timServis;
        private readonly IIgracServis _igracServis;
        private readonly IDialogServis _dialog;
        private readonly ISesija _sesija;

        private Liga? _liga;
        private List<Igrac> _sviIgraci = new();

        public MojTimViewModel(ITimServis timServis, IIgracServis igracServis, IDialogServis dialog, ISesija sesija)
        {
            _timServis = timServis;
            _igracServis = igracServis;
            _dialog = dialog;
            _sesija = sesija;

            NapraviTimCommand = new RelayCommand(_ => NapraviTim(), _ => !ImaTim && !string.IsNullOrWhiteSpace(NazivNovogTima));
            DodajCommand = new RelayCommand(_ => Dodaj(), _ => ImaTim && IzabraniDostupni != null);
            UkloniCommand = new RelayCommand(_ => Ukloni(), _ => IzabranaStavka != null);
            KapitenCommand = new RelayCommand(_ => PostaviKapitena(), _ => IzabranaStavka != null && !IzabranaStavka.JeKapiten);

            FilterOpcije = new List<string> { SvePozicije };
            FilterOpcije.AddRange(Enum.GetNames(typeof(Pozicija)));
        }

        private FantasyTim? _tim;
        public FantasyTim? Tim
        {
            get => _tim;
            private set
            {
                if (SetProperty(ref _tim, value))
                {
                    OnPropertyChanged(nameof(ImaTim));
                    OnPropertyChanged(nameof(NemaTim));
                }
            }
        }

        public bool ImaTim => Tim != null;
        public bool NemaTim => !ImaTim;

        public string NazivLige => _liga?.Naziv ?? string.Empty;

        private string _nazivNovogTima = string.Empty;
        public string NazivNovogTima
        {
            get => _nazivNovogTima;
            set { if (SetProperty(ref _nazivNovogTima, value)) NapraviTimCommand.OsveziMozeLi(); }
        }

        private ObservableCollection<SastavStavka> _sastav = new();
        public ObservableCollection<SastavStavka> Sastav
        {
            get => _sastav;
            private set => SetProperty(ref _sastav, value);
        }

        private SastavStavka? _izabranaStavka;
        public SastavStavka? IzabranaStavka
        {
            get => _izabranaStavka;
            set
            {
                if (SetProperty(ref _izabranaStavka, value))
                {
                    UkloniCommand.OsveziMozeLi();
                    KapitenCommand.OsveziMozeLi();
                }
            }
        }

        public ObservableCollection<Igrac> DostupniIgraci { get; } = new();

        private Igrac? _izabraniDostupni;
        public Igrac? IzabraniDostupni
        {
            get => _izabraniDostupni;
            set { if (SetProperty(ref _izabraniDostupni, value)) DodajCommand.OsveziMozeLi(); }
        }

        public List<string> FilterOpcije { get; }

        private string _izabraniFilter = SvePozicije;
        public string IzabraniFilter
        {
            get => _izabraniFilter;
            set { if (SetProperty(ref _izabraniFilter, value)) PrimeniFilter(); }
        }

        private decimal Potroseno => Sastav.Sum(s => s.Igrac?.Cena ?? 0);

        public string TekstBudzeta
        {
            get
            {
                decimal budzet = _liga?.Budzet ?? 0;
                return $"Budžet: potrošeno {Potroseno:0.0} od {budzet:0.0} M · preostalo {budzet - Potroseno:0.0} M";
            }
        }

        public string TekstSastava
        {
            get
            {
                string poPozicijama = string.Join("   ", PravilaSastava.MaxPoPoziciji.Select(p =>
                    $"{p.Key}: {Sastav.Count(s => s.Igrac?.Pozicija == p.Key)}/{p.Value}"));
                return $"Igrača: {Sastav.Count}/{PravilaSastava.MaxIgraca}   ·   {poPozicijama}";
            }
        }

        public string TekstKapitena
        {
            get
            {
                var kapiten = Sastav.FirstOrDefault(s => s.JeKapiten);
                return kapiten?.Igrac != null
                    ? $"Kapiten: {kapiten.Igrac.PunoIme} (donosi duple bodove)"
                    : "Kapiten nije izabran. Izaberi igrača iz tima i klikni Postavi za kapitena.";
            }
        }

        public RelayCommand NapraviTimCommand { get; }
        public RelayCommand DodajCommand { get; }
        public RelayCommand UkloniCommand { get; }
        public RelayCommand KapitenCommand { get; }

        public override void Aktiviraj() => Ucitaj();

        public void Ucitaj()
        {
            try
            {
                _liga = _timServis.VratiPodrazumevanuLigu();

                var korisnik = _sesija.TrenutniKorisnik;
                Tim = korisnik == null ? null : _timServis.VratiTimKorisnika(korisnik.Id, _liga.Id);

                _sviIgraci = _igracServis.VratiSve();

                var stavke = Tim?.Sastav
                    .OrderBy(s => s.Igrac?.Pozicija)
                    .ThenBy(s => s.Igrac?.Prezime)
                    .ToList() ?? new List<SastavStavka>();
                Sastav = new ObservableCollection<SastavStavka>(stavke);

                PrimeniFilter();
                OsveziPregled();
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri učitavanju tima.");
            }
        }

        private void PrimeniFilter()
        {
            var uTimu = Sastav.Select(s => s.IgracId).ToHashSet();
            IEnumerable<Igrac> rezultat = _sviIgraci.Where(i => !uTimu.Contains(i.Id));

            if (IzabraniFilter != SvePozicije && Enum.TryParse(IzabraniFilter, out Pozicija p))
                rezultat = rezultat.Where(i => i.Pozicija == p);

            DostupniIgraci.Clear();
            foreach (var igrac in rezultat.OrderBy(i => i.Pozicija).ThenByDescending(i => i.Cena))
                DostupniIgraci.Add(igrac);
        }

        private void OsveziPregled()
        {
            OnPropertyChanged(nameof(NazivLige));
            OnPropertyChanged(nameof(TekstBudzeta));
            OnPropertyChanged(nameof(TekstSastava));
            OnPropertyChanged(nameof(TekstKapitena));
            NapraviTimCommand.OsveziMozeLi();
            DodajCommand.OsveziMozeLi();
            UkloniCommand.OsveziMozeLi();
            KapitenCommand.OsveziMozeLi();
        }

        private void NapraviTim()
        {
            var korisnik = _sesija.TrenutniKorisnik;
            if (korisnik == null || _liga == null) return;

            try
            {
                _timServis.NapraviTim(korisnik.Id, _liga.Id, NazivNovogTima);
                NazivNovogTima = string.Empty;
                Ucitaj();
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri pravljenju tima.");
            }
        }

        private void Dodaj()
        {
            if (Tim == null || IzabraniDostupni == null) return;

            try
            {
                _timServis.DodajIgraca(Tim.Id, IzabraniDostupni.Id);
                Ucitaj();
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri dodavanju igrača.");
            }
        }

        private void Ukloni()
        {
            if (Tim == null || IzabranaStavka == null) return;

            try
            {
                _timServis.UkloniIgraca(Tim.Id, IzabranaStavka.IgracId);
                Ucitaj();
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri uklanjanju igrača.");
            }
        }

        private void PostaviKapitena()
        {
            if (Tim == null || IzabranaStavka == null) return;

            try
            {
                _timServis.PostaviKapitena(Tim.Id, IzabranaStavka.IgracId);
                Ucitaj();
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri izboru kapitena.");
            }
        }
    }
}