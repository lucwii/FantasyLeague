using System;
using System.Collections.Generic;
using System.Linq;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;
using FantasyLeague.Core.ViewModels;
using Xunit;

namespace FantasyLeague.Tests
{
    public class LazniKoloServis : IKoloServis
    {
        public List<Kolo> Kola = new()
        {
            new Kolo { Id = 1, Broj = 1, Datum = new DateTime(2026, 12, 1) },
            new Kolo { Id = 2, Broj = 2, Datum = new DateTime(2026, 12, 8), Zakljucano = true },
        };
        public int BrojCuvanja;

        public List<Kolo> VratiSvaKola() => Kola.ToList();

        public Kolo DodajKolo(int broj, DateTime datum)
        {
            if (Kola.Any(k => k.Broj == broj))
                throw new ValidacijaException($"Kolo {broj} već postoji.");

            var novo = new Kolo { Id = Kola.Max(k => k.Id) + 1, Broj = broj, Datum = datum };
            Kola.Add(novo);
            return novo;
        }

        public void ObrisiKolo(int id) => Kola.RemoveAll(k => k.Id == id);

        public void PostaviZakljucano(int koloId, bool zakljucano) =>
            Kola.First(k => k.Id == koloId).Zakljucano = zakljucano;

        public List<UcinakStavka> VratiUcinkeKola(int koloId) => new()
        {
            new UcinakStavka { IgracId = 1, Igrac = "Marko Petrović", Pozicija = Pozicija.Golman },
            new UcinakStavka { IgracId = 2, Igrac = "Dušan Stanković", Pozicija = Pozicija.Napad },
        };

        public void SacuvajUcinke(int koloId, IEnumerable<UcinakStavka> stavke)
        {
            foreach (var s in stavke)
                s.ProveriPravila();
            BrojCuvanja++;
        }
    }

    public class KolaViewModelTests
    {
        private static KolaViewModel NapraviVm(LazniKoloServis servis, LazniDialogServis dialog)
        {
            var sesija = new LaznaSesija();
            sesija.Prijavi(new Korisnik { KorisnickoIme = "admin", Uloga = Uloga.Admin });

            var vm = new KolaViewModel(servis, dialog, sesija);
            vm.Aktiviraj();
            return vm;
        }

        [Fact]
        public void Aktiviraj_UcitavaKolaIPredlazeSledeciBroj()
        {
            var vm = NapraviVm(new LazniKoloServis(), new LazniDialogServis());

            Assert.Equal(2, vm.Kola.Count);
            Assert.Equal(2, vm.IzabranoKolo!.Broj);   
            Assert.Equal(3, vm.BrojNovogKola); 
        }

        [Fact]
        public void ZakljucanoKolo_UcinakNeMozeDaSeSacuva()
        {
            var vm = NapraviVm(new LazniKoloServis(), new LazniDialogServis());

            vm.IzabranoKolo = vm.Kola.First(k => k.Zakljucano);

            Assert.True(vm.UcinakSamoZaCitanje);
            Assert.False(vm.SacuvajUcinakCommand.CanExecute(null));
        }

        [Fact]
        public void SacuvajUcinak_IgracBezMinutaSaGolom_PrikazujeGreskuINeCuva()
        {
            var servis = new LazniKoloServis();
            var dialog = new LazniDialogServis();
            var vm = NapraviVm(servis, dialog);
            vm.IzabranoKolo = vm.Kola.First(k => !k.Zakljucano);

            vm.Ucinci[1].Minuti = 0;
            vm.Ucinci[1].Golovi = 1;
            vm.SacuvajUcinakCommand.Execute(null);

            Assert.StartsWith("Dušan Stanković:", dialog.PoslednjaGreska);
            Assert.Equal(0, servis.BrojCuvanja);
        }

        [Fact]
        public void DodajKolo_SaBrojemKojiVecPostoji_PrikazujeGresku()
        {
            var dialog = new LazniDialogServis();
            var vm = NapraviVm(new LazniKoloServis(), dialog);

            vm.BrojNovogKola = 1;
            vm.DodajKoloCommand.Execute(null);

            Assert.Equal("Kolo 1 već postoji.", dialog.PoslednjaGreska);
        }
    }
}