using System;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;

namespace FantasyLeague.Core.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IAuthServis _auth;
        private readonly ISesija _sesija;

        public event Action? PrijavaUspesna;

        public LoginViewModel(IAuthServis auth, ISesija sesija)
        {
            _auth = auth;
            _sesija = sesija;

            PotvrdiCommand = new RelayCommand(_ => Potvrdi(), _ => MozeDaPotvrdi());
            PrebaciRezimCommand = new RelayCommand(_ => JeRegistracija = !JeRegistracija);
        }

        private string _korisnickoIme = string.Empty;
        public string KorisnickoIme
        {
            get => _korisnickoIme;
            set { if (SetProperty(ref _korisnickoIme, value)) PotvrdiCommand.OsveziMozeLi(); }
        }

        private string _lozinka = string.Empty;
        public string Lozinka
        {
            get => _lozinka;
            set { if (SetProperty(ref _lozinka, value)) PotvrdiCommand.OsveziMozeLi(); }
        }

        private string _ponovljenaLozinka = string.Empty;
        public string PonovljenaLozinka
        {
            get => _ponovljenaLozinka;
            set { if (SetProperty(ref _ponovljenaLozinka, value)) PotvrdiCommand.OsveziMozeLi(); }
        }

        private string _greska = string.Empty;
        public string Greska
        {
            get => _greska;
            set => SetProperty(ref _greska, value);
        }

        private bool _jeRegistracija;
        public bool JeRegistracija
        {
            get => _jeRegistracija;
            set
            {
                if (SetProperty(ref _jeRegistracija, value))
                {
                    Greska = string.Empty;
                    OnPropertyChanged(nameof(Naslov));
                    OnPropertyChanged(nameof(TekstDugmeta));
                    OnPropertyChanged(nameof(TekstPrebacivanja));
                    PotvrdiCommand.OsveziMozeLi();
                }
            }
        }

        public string Naslov => JeRegistracija ? "Registracija" : "Prijava";
        public string TekstDugmeta => JeRegistracija ? "Registruj se" : "Prijavi se";
        public string TekstPrebacivanja => JeRegistracija ? "Već imaš nalog? Prijavi se" : "Nemaš nalog? Registruj se";

        public RelayCommand PotvrdiCommand { get; }
        public RelayCommand PrebaciRezimCommand { get; }

        private bool MozeDaPotvrdi() =>
            !string.IsNullOrWhiteSpace(KorisnickoIme) &&
            !string.IsNullOrEmpty(Lozinka) &&
            (!JeRegistracija || !string.IsNullOrEmpty(PonovljenaLozinka));

        private void Potvrdi()
        {
            try
            {
                Korisnik korisnik = JeRegistracija
                    ? _auth.Registracija(KorisnickoIme.Trim(), Lozinka, PonovljenaLozinka)
                    : _auth.Prijava(KorisnickoIme.Trim(), Lozinka);

                _sesija.Prijavi(korisnik);
                Greska = string.Empty;
                PrijavaUspesna?.Invoke();
            }
            catch (ValidacijaException ex)
            {
                Greska = ex.Message;
            }
            catch (Exception)
            {
                Greska = "Došlo je do greške. Pokušaj ponovo.";
            }
        }
    }
}