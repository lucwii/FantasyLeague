using System.Collections.Generic;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;
using Xunit;

namespace FantasyLeague.Tests
{
    public class UvozIgracaTests
    {
        [Fact]
        public void PreskaceDuplikateIPrijavljujeNeispravne()
        {
            var postojeci = new List<Igrac>
            {
                new Igrac { Id = 1, Ime = "Ivan", Prezime = "Đorđević", Klub = "TSC", Pozicija = Pozicija.Odbrana, Cena = 5 }
            };
            var ulaz = new List<IgracPodaci>
            {
                new IgracPodaci { Ime = "ivan", Prezime = "ĐORĐEVIĆ", Klub = "TSC", Pozicija = Pozicija.Odbrana, Cena = 5 }, 
                new IgracPodaci { Ime = "Novi", Prezime = "Igrač", Klub = "TSC", Pozicija = Pozicija.Napad, Cena = 6 },     
                new IgracPodaci { Ime = "Skupi", Prezime = "Igrač", Klub = "TSC", Pozicija = Pozicija.Napad, Cena = 50 },   
            };

            var (zaDodavanje, rezultat) = UvozIgraca.Pripremi(ulaz, postojeci);

            Assert.Single(zaDodavanje);
            Assert.Equal(1, rezultat.Preskoceno);
            Assert.Single(rezultat.Greske);
            Assert.StartsWith("Red 3", rezultat.Greske[0]);
        }
    }
}