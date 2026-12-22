using System.Collections.Generic;
using System.Linq;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;
using FantasyLeague.Core.ViewModels;
using Xunit;

namespace FantasyLeague.Tests
{
    public class LazniTimServis : ITimServis
    {
        public Liga Liga = new() { Id = 1, Naziv = "Liga drugara", Budzet = 100m };
        public List<FantasyTim> Timovi = new();
        private readonly List<Igrac> _igraci;

        public LazniTimServis(List<Igrac> igraci) { _igraci = igraci; }

        public Liga VratiPodrazumevanuLigu() => Liga;

        public FantasyTim? VratiTimKorisnika(int korisnikId, int ligaId) =>
            Timovi.FirstOrDefault(t => t.KorisnikId == korisnikId && t.LigaId == ligaId);

        public FantasyTim NapraviTim(int korisnikId, int ligaId, string naziv)
        {
            var tim = new FantasyTim { Id = Timovi.Count + 1, KorisnikId = korisnikId, LigaId = ligaId, Naziv = naziv };
            Timovi.Add(tim);
            return tim;
        }

        public void DodajIgraca(int timId, int igracId)
        {
            var tim = Timovi.First(t => t.Id == timId);
            var igrac = _igraci.First(i => i.Id == igracId);
            PravilaSastava.ProveriDodavanje(tim.Sastav.Select(s => s.Igrac!).ToList(), igrac, Liga.Budzet);
            tim.Sastav.Add(new SastavStavka { FantasyTimId = timId, IgracId = igracId, Igrac = igrac });
        }

        public void UkloniIgraca(int timId, int igracId) =>
            Timovi.First(t => t.Id == timId).Sastav.RemoveAll(s => s.IgracId == igracId);

        public void PostaviKapitena(int timId, int igracId)
        {
            foreach (var s in Timovi.First(t => t.Id == timId).Sastav)
                s.JeKapiten = s.IgracId == igracId;
        }
    }

    public class MojTimViewModelTests
    {
        private static List<Igrac> Igraci() => new()
        {
            new Igrac { Id = 1, Ime = "Marko", Prezime = "Petrović", Klub = "Partizan", Pozicija = Pozicija.Golman, Cena = 5m },
            new Igrac { Id = 2, Ime = "Stefan", Prezime = "Lazić", Klub = "Crvena zvezda", Pozicija = Pozicija.Golman, Cena = 5.5m },
            new Igrac { Id = 3, Ime = "Dušan", Prezime = "Stanković", Klub = "Crvena zvezda", Pozicija = Pozicija.Napad, Cena = 9.5m },
        };

        private static (MojTimViewModel vm, LazniDialogServis dialog) Napravi()
        {
            var igraci = Igraci();
            var sesija = new LaznaSesija();
            sesija.Prijavi(new Korisnik { Id = 7, KorisnickoIme = "marko", Uloga = Uloga.Menadzer });
            var dialog = new LazniDialogServis();

            var vm = new MojTimViewModel(new LazniTimServis(igraci), new LazniIgracServis { Lista = igraci }, dialog, sesija);
            vm.Aktiviraj();
            return (vm, dialog);
        }

        [Fact]
        public void BezTima_PrikazujeSeFormaZaPravljenje()
        {
            var (vm, _) = Napravi();

            Assert.True(vm.NemaTim);
            Assert.False(vm.NapraviTimCommand.CanExecute(null)); 

            vm.NazivNovogTima = "Marko FC";
            Assert.True(vm.NapraviTimCommand.CanExecute(null));
        }

        [Fact]
        public void DodatIgrac_PrelaziUSastavINestajeIzDostupnih()
        {
            var (vm, _) = Napravi();
            vm.NazivNovogTima = "Marko FC";
            vm.NapraviTimCommand.Execute(null);

            vm.IzabraniDostupni = vm.DostupniIgraci.First(i => i.Id == 1);
            vm.DodajCommand.Execute(null);

            Assert.Single(vm.Sastav);
            Assert.DoesNotContain(vm.DostupniIgraci, i => i.Id == 1);
        }

        [Fact]
        public void DrugiGolman_PrikazujeGreskuINeDodajeSe()
        {
            var (vm, dialog) = Napravi();
            vm.NazivNovogTima = "Marko FC";
            vm.NapraviTimCommand.Execute(null);
            vm.IzabraniDostupni = vm.DostupniIgraci.First(i => i.Id == 1);
            vm.DodajCommand.Execute(null);

            vm.IzabraniDostupni = vm.DostupniIgraci.First(i => i.Id == 2);
            vm.DodajCommand.Execute(null);

            Assert.Single(vm.Sastav);
            Assert.Contains("Golman", dialog.PoslednjaGreska);
        }

        [Fact]
        public void PostaviKapitena_MenjaTekstKapitena()
        {
            var (vm, _) = Napravi();
            vm.NazivNovogTima = "Marko FC";
            vm.NapraviTimCommand.Execute(null);
            vm.IzabraniDostupni = vm.DostupniIgraci.First(i => i.Id == 3);
            vm.DodajCommand.Execute(null);

            vm.IzabranaStavka = vm.Sastav[0];
            vm.KapitenCommand.Execute(null);

            Assert.StartsWith("Kapiten: Dušan Stanković", vm.TekstKapitena);
        }
    }
}