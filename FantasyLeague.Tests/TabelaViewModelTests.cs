using System.Collections.Generic;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;
using FantasyLeague.Core.ViewModels;
using Xunit;

namespace FantasyLeague.Tests
{
    public class LazniTabelaServis : ITabelaServis
    {
        public Liga Liga = new() { Id = 1, Naziv = "Liga drugara", SistemBodovanja = TipBodovanja.Klasicno };
        public TipBodovanja? PromenjenNa;

        public Liga VratiPodrazumevanuLigu() => Liga;
        public int BrojZavrsenihKola() => 2;

        public List<RedTabele> VratiTabelu(int ligaId) => new()
        {
            new RedTabele { Mesto = 1, TimId = 1, KorisnikId = 5, NazivTima = "Alfa", Ukupno = 30 },
            new RedTabele { Mesto = 2, TimId = 2, KorisnikId = 7, NazivTima = "Marko FC", Ukupno = 20 },
        };

        public List<StavkaBodova> VratiBodoveTima(int timId) =>
            new() { new StavkaBodova { Igrac = "Igrač tima " + timId, Bodovi = 10 } };

        public void PromeniSistemBodovanja(int ligaId, TipBodovanja tip)
        {
            PromenjenNa = tip;
            Liga.SistemBodovanja = tip;
        }
    }

    public class LazniPdfIzvestaj : IPdfIzvestaj
    {
        public IzvestajPodaci? Podaci;
        public void Sacuvaj(string putanja, IzvestajPodaci podaci) => Podaci = podaci;
    }

    public class TabelaViewModelTests
    {
        private static TabelaViewModel Napravi(Uloga uloga, LazniTabelaServis servis)
        {
            var sesija = new LaznaSesija();
            sesija.Prijavi(new Korisnik { Id = 7, KorisnickoIme = "marko", Uloga = uloga });
            var dialog = new LazniDialogServis { OdgovorNaPotvrdu = true };

            var vm = new TabelaViewModel(servis, dialog, sesija, new LazniPdfIzvestaj(), new LazniFajlDialog()); 
            vm.Aktiviraj();
            return vm;
        }

        [Fact]
        public void Ucitavanje_OznacavaIBiraMojTim()
        {
            var vm = Napravi(Uloga.Menadzer, new LazniTabelaServis());

            Assert.True(vm.Redovi[1].JeMojTim);
            Assert.False(vm.Redovi[0].JeMojTim);
            Assert.Equal(2, vm.IzabraniRed!.TimId);
            Assert.Equal("Igrač tima 2", vm.BodoviTima[0].Igrac);
        }

        [Fact]
        public void Menadzer_NeMozeDaMenjaSistemBodovanja()
        {
            var vm = Napravi(Uloga.Menadzer, new LazniTabelaServis());
            vm.IzabraniSistem = TipBodovanja.SamoGolovi;

            Assert.False(vm.SacuvajSistemCommand.CanExecute(null));
        }

        [Fact]
        public void Admin_MenjaSistemBodovanja()
        {
            var servis = new LazniTabelaServis();
            var vm = Napravi(Uloga.Admin, servis);

            Assert.False(vm.SacuvajSistemCommand.CanExecute(null));

            vm.IzabraniSistem = TipBodovanja.SamoGolovi;
            vm.SacuvajSistemCommand.Execute(null);

            Assert.Equal(TipBodovanja.SamoGolovi, servis.PromenjenNa);
            Assert.Contains("Samo golovi", vm.Opis);
        }

        [Fact]
        public void SacuvajPdf_SaljePodatkeSaEkrana()
        {
            var sesija = new LaznaSesija();
            sesija.Prijavi(new Korisnik { Id = 7, KorisnickoIme = "marko", Uloga = Uloga.Menadzer });
            var pdf = new LazniPdfIzvestaj();
            var vm = new TabelaViewModel(new LazniTabelaServis(), new LazniDialogServis(), sesija,
                                         pdf, new LazniFajlDialog { Putanja = "izvestaj.pdf" });
            vm.Aktiviraj();

            vm.SacuvajPdfCommand.Execute(null);

            Assert.NotNull(pdf.Podaci);
            Assert.Equal(2, pdf.Podaci!.Tabela.Count);
            Assert.Equal("Marko FC", pdf.Podaci.NazivTima);
            Assert.Equal("marko", pdf.Podaci.Napravio);
        }

        [Fact]
        public void SacuvajPdf_Odustajanje_NePraviIzvestaj()
        {
            var pdf = new LazniPdfIzvestaj();
            var vm = new TabelaViewModel(new LazniTabelaServis(), new LazniDialogServis(), new LaznaSesija(),
                                         pdf, new LazniFajlDialog { Putanja = null });
            vm.Aktiviraj();

            vm.SacuvajPdfCommand.Execute(null);

            Assert.Null(pdf.Podaci);
        }
    }
}