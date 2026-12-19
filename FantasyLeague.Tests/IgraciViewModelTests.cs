using System.Collections.Generic;
using System.Linq;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;
using FantasyLeague.Core.ViewModels;
using Xunit;

namespace FantasyLeague.Tests
{
    public class LazniIgracServis : IIgracServis
    {
        public List<Igrac> Lista = new()
        {
            new Igrac { Id = 1, Ime = "Marko",  Prezime = "Petrović", Klub = "Partizan",      Pozicija = Pozicija.Golman, Cena = 5m },
            new Igrac { Id = 2, Ime = "Dušan",  Prezime = "Stanković", Klub = "Crvena zvezda", Pozicija = Pozicija.Napad,  Cena = 9m },
            new Igrac { Id = 3, Ime = "Nikola", Prezime = "Ilić",     Klub = "Partizan",      Pozicija = Pozicija.Vezni,  Cena = 7m },
        };
        public bool ObrisiPozvan;
        public bool OdbijBrisanje;

        public List<Igrac> VratiSve() => Lista.ToList();
        public void Dodaj(Igrac igrac) => Lista.Add(igrac);
        public void Izmeni(Igrac igrac) { }
        public void Obrisi(int id)
        {
            if (OdbijBrisanje) throw new ValidacijaException("Igrač ne može da se obriše.");
            ObrisiPozvan = true;
            Lista.RemoveAll(i => i.Id == id);
        }
    }

    public class LazniDialogServis : IDialogServis
    {
        public bool OdgovorNaPotvrdu = true;
        public string? PoslednjaGreska;

        public bool Potvrdi(string poruka) => OdgovorNaPotvrdu;
        public void PrikaziGresku(string poruka) => PoslednjaGreska = poruka;
        public void PrikaziInfo(string poruka) { }
    }

    public class IgraciViewModelTests
    {
        private static IgraciViewModel NapraviVm(LazniIgracServis servis, LazniDialogServis dialog)
        {
            var sesija = new LaznaSesija();
            sesija.Prijavi(new Korisnik { KorisnickoIme = "admin", Uloga = Uloga.Admin });

            var vm = new IgraciViewModel(servis, dialog, sesija);
            vm.Ucitaj();
            return vm;
        }

        [Fact]
        public void SacuvajCommand_JeOnemogucen_KadImeNijeUneto()
        {
            var vm = NapraviVm(new LazniIgracServis(), new LazniDialogServis());

            vm.Ime = "";
            vm.Prezime = "Petrović";
            vm.Klub = "Partizan";

            Assert.False(vm.SacuvajCommand.CanExecute(null));
        }

        [Fact]
        public void Pretraga_PoKlubu_VracaSamoIgraceTogKluba()
        {
            var vm = NapraviVm(new LazniIgracServis(), new LazniDialogServis());

            vm.Pretraga = "partizan";

            Assert.Equal(2, vm.Igraci.Count);
            Assert.All(vm.Igraci, i => Assert.Equal("Partizan", i.Klub));
        }

        [Fact]
        public void Filter_PoPoziciji_VracaSamoNapadace()
        {
            var vm = NapraviVm(new LazniIgracServis(), new LazniDialogServis());

            vm.IzabraniFilter = "Napad";

            Assert.Single(vm.Igraci);
            Assert.Equal(Pozicija.Napad, vm.Igraci[0].Pozicija);
        }

        [Fact]
        public void Obrisi_NeBriseIgraca_KadKorisnikOdbijePotvrdu()
        {
            var servis = new LazniIgracServis();
            var dialog = new LazniDialogServis { OdgovorNaPotvrdu = false };
            var vm = NapraviVm(servis, dialog);

            vm.IzabraniIgrac = vm.Igraci[0];
            vm.ObrisiCommand.Execute(null);

            Assert.False(servis.ObrisiPozvan);
            Assert.Equal(3, vm.Igraci.Count);
        }

        [Fact]
        public void Obrisi_PrikazujeGresku_KadIgracNeSmeDaSeObrise()
        {
            var servis = new LazniIgracServis { OdbijBrisanje = true };
            var dialog = new LazniDialogServis();
            var vm = NapraviVm(servis, dialog);

            vm.IzabraniIgrac = vm.Igraci[0];
            vm.ObrisiCommand.Execute(null);

            Assert.Equal("Igrač ne može da se obriše.", dialog.PoslednjaGreska);
        }

        [Fact]
        public void Menadzer_NeMozeDaSacuvaIgraca()
        {
            var sesija = new LaznaSesija();
            sesija.Prijavi(new Korisnik { KorisnickoIme = "marko", Uloga = Uloga.Menadzer });
            var vm = new IgraciViewModel(new LazniIgracServis(), new LazniDialogServis(), sesija);
            vm.Ucitaj();

            vm.Ime = "Novi";
            vm.Prezime = "Igrač";
            vm.Klub = "TSC";

            Assert.False(vm.MozeDaMenja);
            Assert.False(vm.SacuvajCommand.CanExecute(null));
        }
    }
}