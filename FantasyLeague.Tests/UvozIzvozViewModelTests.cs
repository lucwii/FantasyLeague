using FantasyLeague.Core.Services;
using FantasyLeague.Core.ViewModels;
using Xunit;

namespace FantasyLeague.Tests
{
    public class LazniFajlDialog : IFajlDialogServis
    {
        public string? Putanja; 
        public string? IzaberiFajlZaUvoz() => Putanja;
        public string? IzaberiFajlZaIzvoz(string predlozenoIme) => Putanja;
        public string? IzaberiFajlZaPdf(string predlozenoIme) => Putanja;
    }

    public class LazniUvozIzvozServis : IUvozIzvozServis
    {
        public int BrojPoziva;

        public int Izvezi(string putanja) { BrojPoziva++; return 5; }

        public RezultatUvoza Uvezi(string putanja)
        {
            BrojPoziva++;
            var r = new RezultatUvoza { Dodato = 2, Preskoceno = 1 };
            r.Greske.Add("Red 3 (Pera Perić): neispravna cena.");
            return r;
        }
    }

    public class UvozIzvozViewModelTests
    {
        [Fact]
        public void Odustajanje_NePozivaServis()
        {
            var servis = new LazniUvozIzvozServis();
            var vm = new UvozIzvozViewModel(servis, new LazniFajlDialog(), new LazniDialogServis());

            vm.UveziCommand.Execute(null);

            Assert.Equal(0, servis.BrojPoziva);
        }

        [Fact]
        public void Uvoz_PrikazujeSazetakIGreske()
        {
            var vm = new UvozIzvozViewModel(new LazniUvozIzvozServis(),
                new LazniFajlDialog { Putanja = "igraci.json" }, new LazniDialogServis());

            vm.UveziCommand.Execute(null);

            Assert.Contains("Dodato: 2", vm.Status);
            Assert.True(vm.ImaGresaka);
            Assert.Single(vm.Greske);
        }

        [Fact]
        public void Izvoz_PrikazujeBrojIzvezenih()
        {
            var vm = new UvozIzvozViewModel(new LazniUvozIzvozServis(),
                new LazniFajlDialog { Putanja = "igraci.xml" }, new LazniDialogServis());

            vm.IzveziCommand.Execute(null);

            Assert.StartsWith("Izvezeno 5 igrača", vm.Status);
        }
    }
}