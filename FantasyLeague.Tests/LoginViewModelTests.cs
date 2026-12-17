using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;
using FantasyLeague.Core.ViewModels;
using Xunit;

namespace FantasyLeague.Tests
{
    public class LaznaSesija : ISesija
    {
        public Korisnik? TrenutniKorisnik { get; private set; }
        public bool JePrijavljen => TrenutniKorisnik != null;
        public bool JeAdmin => TrenutniKorisnik?.Uloga == Uloga.Admin;
        public void Prijavi(Korisnik korisnik) => TrenutniKorisnik = korisnik;
        public void Odjavi() => TrenutniKorisnik = null;
    }

    public class LazniAuthServis : IAuthServis
    {
        public Korisnik Prijava(string korisnickoIme, string lozinka)
        {
            if (korisnickoIme == "admin" && lozinka == "admin123")
                return new Korisnik { Id = 1, KorisnickoIme = "admin", Uloga = Uloga.Admin };

            throw new ValidacijaException("Pogrešno korisničko ime ili lozinka.");
        }

        public Korisnik Registracija(string korisnickoIme, string lozinka, string ponovljenaLozinka)
        {
            if (lozinka != ponovljenaLozinka)
                throw new ValidacijaException("Lozinke se ne poklapaju.");

            return new Korisnik { Id = 2, KorisnickoIme = korisnickoIme, Uloga = Uloga.Menadzer };
        }
    }

    public class LoginViewModelTests
    {
        [Fact]
        public void Prijava_SaPogresnomLozinkom_PrikazujeGreskuINePrijavljuje()
        {
            var sesija = new LaznaSesija();
            var vm = new LoginViewModel(new LazniAuthServis(), sesija);

            vm.KorisnickoIme = "admin";
            vm.Lozinka = "pogresna";
            vm.PotvrdiCommand.Execute(null);

            Assert.Equal("Pogrešno korisničko ime ili lozinka.", vm.Greska);
            Assert.False(sesija.JePrijavljen);
        }

        [Fact]
        public void Prijava_Uspesna_PrijavljujeKorisnikaIJavljaDogadjaj()
        {
            var sesija = new LaznaSesija();
            var vm = new LoginViewModel(new LazniAuthServis(), sesija);
            bool dogadjajPokrenut = false;
            vm.PrijavaUspesna += () => dogadjajPokrenut = true;

            vm.KorisnickoIme = "admin";
            vm.Lozinka = "admin123";
            vm.PotvrdiCommand.Execute(null);

            Assert.True(dogadjajPokrenut);
            Assert.True(sesija.JeAdmin);
        }

        [Fact]
        public void Registracija_BezPonovljeneLozinke_DugmeJeOnemoguceno()
        {
            var vm = new LoginViewModel(new LazniAuthServis(), new LaznaSesija());

            vm.JeRegistracija = true;
            vm.KorisnickoIme = "marko";
            vm.Lozinka = "abc123";

            Assert.False(vm.PotvrdiCommand.CanExecute(null));
        }

        [Fact]
        public void PrebaciRezim_MenjaNaslovIBriseGresku()
        {
            var vm = new LoginViewModel(new LazniAuthServis(), new LaznaSesija());
            vm.Greska = "neka greška";

            vm.PrebaciRezimCommand.Execute(null);

            Assert.Equal("Registracija", vm.Naslov);
            Assert.Equal(string.Empty, vm.Greska);
        }
    }
}