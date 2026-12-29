using FantasyLeague.Core.Models;
using FantasyLeague.Core.ViewModels;
using Xunit;

namespace FantasyLeague.Tests
{
    public class MainViewModelTests
    {
        private static (MainViewModel main, IgraciViewModel igraci, LaznaSesija sesija) Napravi(Uloga uloga)
        {
            var sesija = new LaznaSesija();
            sesija.Prijavi(new Korisnik { KorisnickoIme = "marko", Uloga = uloga });

            var igraci = new IgraciViewModel(new LazniIgracServis(), new LazniDialogServis(), sesija);
            var mojTim = new MojTimViewModel(new LazniTimServis(new LazniIgracServis().Lista),
                                             new LazniIgracServis(), new LazniDialogServis(), sesija);
            var kola = new KolaViewModel(new LazniKoloServis(), new LazniDialogServis(), sesija);
            var tabela = new TabelaViewModel(new LazniTabelaServis(), new LazniDialogServis(), sesija,
                                 new LazniPdfIzvestaj(), new LazniFajlDialog());
            var uvoz = new UvozIzvozViewModel(new LazniUvozIzvozServis(), new LazniFajlDialog(), new LazniDialogServis());
            var main = new MainViewModel(sesija, new PocetnaViewModel(sesija), igraci, mojTim, tabela, kola, uvoz); 
            return (main, igraci, sesija);
        }

        [Fact]
        public void PosleOtvaranja_PrikazujeSePocetna()
        {
            var (main, _, _) = Napravi(Uloga.Admin);

            Assert.IsType<PocetnaViewModel>(main.TrenutniEkran);
        }

        [Fact]
        public void IzborIgracaUMeniju_PrikazujeIgraceIUcitavaListu()
        {
            var (main, igraci, _) = Napravi(Uloga.Admin);

            main.IzabranaStavka = main.Meni[1];

            Assert.Same(igraci, main.TrenutniEkran);
            Assert.Equal(3, igraci.Igraci.Count);
        }

        [Fact]
        public void Odjava_BriseSesijuIJavljaDogadjaj()
        {
            var (main, _, sesija) = Napravi(Uloga.Menadzer);
            bool dogadjaj = false;
            main.OdjavaZatrazena += () => dogadjaj = true;

            main.OdjavaCommand.Execute(null);

            Assert.True(dogadjaj);
            Assert.False(sesija.JePrijavljen);
        }

        [Fact]
        public void Uloga_ZaMenadzera_PiseMenadzer()
        {
            var (main, _, _) = Napravi(Uloga.Menadzer);

            Assert.Equal("Menadžer", main.Uloga);
        }

        [Fact]
        public void Menadzer_NeVidiKolaUMeniju_AAdminVidi()
        {
            var (menadzer, _, _) = Napravi(Uloga.Menadzer);
            var (admin, _, _) = Napravi(Uloga.Admin);

            Assert.DoesNotContain(menadzer.Meni, s => s.Naziv == "Kola i učinak");
            Assert.Contains(admin.Meni, s => s.Naziv == "Kola i učinak");
        }
    }
}