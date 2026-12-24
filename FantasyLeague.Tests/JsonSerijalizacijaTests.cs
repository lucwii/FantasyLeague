using System.Collections.Generic;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;
using Xunit;

namespace FantasyLeague.Tests
{
    public class JsonSerijalizacijaTests
    {
        [Fact]
        public void UpisPaCitanje_DajeIstePodatke()
        {
            var s = new JsonSerijalizatorIgraca();
            var tekst = s.Serijalizuj(new List<IgracPodaci>
            {
                new IgracPodaci { Ime = "Ivan", Prezime = "Đorđević", Klub = "TSC", Pozicija = Pozicija.Odbrana, Cena = 5.5m }
            });

            Assert.Contains("Đorđević", tekst);
            Assert.Contains("\"Odbrana\"", tekst);

            var nazad = s.Deserijalizuj(tekst);
            Assert.Single(nazad);
            Assert.Equal("Đorđević", nazad[0].Prezime);
            Assert.Equal(5.5m, nazad[0].Cena);
        }

        [Fact]
        public void PokvarenJson_BacaRazumljivuGresku()
        {
            var ex = Assert.Throws<ValidacijaException>(
                () => new JsonSerijalizatorIgraca().Deserijalizuj("[{ \"Ime\": "));

            Assert.StartsWith("Fajl nije ispravan JSON", ex.Message);
        }
    }
}