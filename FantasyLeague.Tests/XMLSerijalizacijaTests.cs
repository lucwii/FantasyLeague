using System.Collections.Generic;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;
using Xunit;

namespace FantasyLeague.Tests
{
    public class XmlSerijalizacijaTests
    {
        [Fact]
        public void UpisPaCitanje_DajeIstePodatke()
        {
            var s = new XmlSerijalizatorIgraca();
            var tekst = s.Serijalizuj(new List<IgracPodaci>
            {
                new IgracPodaci { Ime = "Ivan", Prezime = "Đorđević", Klub = "TSC", Pozicija = Pozicija.Odbrana, Cena = 5.5m }
            });

            Assert.Contains("<Igrac>", tekst);

            var nazad = s.Deserijalizuj(tekst);
            Assert.Single(nazad);
            Assert.Equal("Đorđević", nazad[0].Prezime);
            Assert.Equal(5.5m, nazad[0].Cena);
        }

        [Fact]
        public void PogresnaStruktura_BacaRazumljivuGresku()
        {
            var ex = Assert.Throws<ValidacijaException>(
                () => new XmlSerijalizatorIgraca().Deserijalizuj("<Nesto/>"));

            Assert.StartsWith("Fajl nije ispravan XML", ex.Message);
        }
    }
}