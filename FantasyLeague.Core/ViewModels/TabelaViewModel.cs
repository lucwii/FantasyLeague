using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;

namespace FantasyLeague.Core.ViewModels
{
    public class TabelaViewModel : BaseViewModel
    {
        private readonly ITabelaServis _servis;
        private readonly IDialogServis _dialog;
        private readonly ISesija _sesija;
        private readonly IPdfIzvestaj _pdf;
        private readonly IFajlDialogServis _fajlDialog;

        private Liga? _liga;
        private int _brojZavrsenihKola;

        public TabelaViewModel(ITabelaServis servis, IDialogServis dialog, ISesija sesija,
                               IPdfIzvestaj pdf, IFajlDialogServis fajlDialog)
        {
            _servis = servis;
            _dialog = dialog;
            _sesija = sesija;
            _pdf = pdf;
            _fajlDialog = fajlDialog;

            SacuvajSistemCommand = new RelayCommand(_ => SacuvajSistem(),
                _ => JeAdmin && _liga != null && IzabraniSistem != _liga.SistemBodovanja);
            SacuvajPdfCommand = new RelayCommand(_ => SacuvajPdf(), _ => Redovi.Count > 0);
        }

        public bool JeAdmin => _sesija.JeAdmin;

        public string NazivLige => _liga == null ? "Tabela lige" : $"Tabela lige – {_liga.Naziv}";

        private string _opis = string.Empty;
        public string Opis
        {
            get => _opis;
            private set => SetProperty(ref _opis, value);
        }

        private string _pravilaBodovanja = string.Empty;
        public string PravilaBodovanja
        {
            get => _pravilaBodovanja;
            private set => SetProperty(ref _pravilaBodovanja, value);
        }

        private ObservableCollection<RedTabele> _redovi = new();
        public ObservableCollection<RedTabele> Redovi
        {
            get => _redovi;
            private set => SetProperty(ref _redovi, value);
        }

        private RedTabele? _izabraniRed;
        public RedTabele? IzabraniRed
        {
            get => _izabraniRed;
            set
            {
                if (SetProperty(ref _izabraniRed, value))
                {
                    OnPropertyChanged(nameof(NaslovDetalja));
                    UcitajDetalje();
                }
            }
        }

        private ObservableCollection<StavkaBodova> _bodoviTima = new();
        public ObservableCollection<StavkaBodova> BodoviTima
        {
            get => _bodoviTima;
            private set => SetProperty(ref _bodoviTima, value);
        }

        public string NaslovDetalja => IzabraniRed == null
            ? "Izaberi tim u tabeli da vidiš bodove po igračima."
            : $"{IzabraniRed.NazivTima} – bodovi po igračima";

        public List<TipBodovanja> SistemiBodovanja { get; } = Enum.GetValues<TipBodovanja>().ToList();

        private TipBodovanja _izabraniSistem;
        public TipBodovanja IzabraniSistem
        {
            get => _izabraniSistem;
            set { if (SetProperty(ref _izabraniSistem, value)) SacuvajSistemCommand.OsveziMozeLi(); }
        }

        public RelayCommand SacuvajSistemCommand { get; }
        public RelayCommand SacuvajPdfCommand { get; }

        public override void Aktiviraj() => Ucitaj();

        public void Ucitaj()
        {
            try
            {
                int? prethodniTim = IzabraniRed?.TimId;

                _liga = _servis.VratiPodrazumevanuLigu();
                _brojZavrsenihKola = _servis.BrojZavrsenihKola();
                var sistem = FabrikaBodovanja.Napravi(_liga.SistemBodovanja);

                int mojId = _sesija.TrenutniKorisnik?.Id ?? 0;
                var redovi = _servis.VratiTabelu(_liga.Id);
                foreach (var r in redovi)
                    r.JeMojTim = r.KorisnikId == mojId;

                Redovi = new ObservableCollection<RedTabele>(redovi);

                Opis = _brojZavrsenihKola == 0
                    ? $"Bodovanje: {sistem.Naziv} · još nema završenih kola (boduju se tek kad admin zaključa kolo)."
                    : $"Bodovanje: {sistem.Naziv} · završenih kola: {_brojZavrsenihKola} · timova: {redovi.Count}";
                PravilaBodovanja = sistem.Opis;

                OnPropertyChanged(nameof(NazivLige));
                IzabraniSistem = _liga.SistemBodovanja;

                IzabraniRed = Redovi.FirstOrDefault(r => r.TimId == prethodniTim)
                              ?? Redovi.FirstOrDefault(r => r.JeMojTim);
                UcitajDetalje();
                SacuvajSistemCommand.OsveziMozeLi();
                SacuvajPdfCommand.OsveziMozeLi();
            }
            catch (ValidacijaException ex)
            {
                _dialog.PrikaziGresku(ex.Message);
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri učitavanju tabele.");
            }
        }

        private void UcitajDetalje()
        {
            if (IzabraniRed == null)
            {
                BodoviTima = new ObservableCollection<StavkaBodova>();
                return;
            }

            try
            {
                BodoviTima = new ObservableCollection<StavkaBodova>(_servis.VratiBodoveTima(IzabraniRed.TimId));
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri učitavanju bodova tima.");
            }
        }

        private void SacuvajSistem()
        {
            if (_liga == null) return;

            var novi = FabrikaBodovanja.Napravi(IzabraniSistem);
            if (!_dialog.Potvrdi($"Promeniti sistem bodovanja na \"{novi.Naziv}\"? Tabela će se odmah preračunati."))
                return;

            try
            {
                _servis.PromeniSistemBodovanja(_liga.Id, IzabraniSistem);
                Ucitaj();
                _dialog.PrikaziInfo($"Sistem bodovanja je promenjen na \"{novi.Naziv}\".");
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri promeni sistema bodovanja.");
            }
        }

        private void SacuvajPdf()
        {
            if (_liga == null) return;

            var putanja = _fajlDialog.IzaberiFajlZaPdf($"izvestaj_{DateTime.Now:yyyy-MM-dd}");
            if (putanja == null) return;  

            var sistem = FabrikaBodovanja.Napravi(_liga.SistemBodovanja);
            var podaci = new IzvestajPodaci
            {
                NazivLige = _liga.Naziv,
                Napravio = _sesija.TrenutniKorisnik?.KorisnickoIme ?? string.Empty,
                Datum = DateTime.Now,
                SistemBodovanja = sistem.Naziv,
                PravilaBodovanja = sistem.Opis,
                BrojZavrsenihKola = _brojZavrsenihKola,
                Tabela = Redovi.ToList(),
                NazivTima = IzabraniRed?.NazivTima,
                BodoviTima = BodoviTima.ToList()
            };

            try
            {
                _pdf.Sacuvaj(putanja, podaci);
                _dialog.PrikaziInfo($"Izveštaj je sačuvan u fajl {Path.GetFileName(putanja)}.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                _dialog.PrikaziGresku("PDF ne može da se sačuva. Proveri da fajl nije otvoren u drugom programu i da imaš pravo upisa u taj folder.");
            }
            catch (Exception)
            {
                _dialog.PrikaziGresku("Došlo je do greške pri pravljenju PDF izveštaja.");
            }
        }
    }
}