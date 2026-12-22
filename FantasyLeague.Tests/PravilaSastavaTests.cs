using System.Collections.Generic;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;
using Xunit;

namespace FantasyLeague.Tests
{
    public class PravilaSastavaTests
    {
        private static Igrac Napravi(int id, Pozicija pozicija, string klub, decimal cena) =>
            new Igrac { Id = id, Ime = "Igrač", Prezime = id.ToString(), Klub = klub, Pozicija = pozicija, Cena = cena };

        [Fact]
        public void DrugiGolman_NeMozeDaSeDoda()
        {
            var sastav = new List<Igrac> { Napravi(1, Pozicija.Golman, "Partizan", 5) };
            var novi = Napravi(2, Pozicija.Golman, "TSC", 5);

            var ex = Assert.Throws<ValidacijaException>(() => PravilaSastava.ProveriDodavanje(sastav, novi, 100));
            Assert.Contains("Golman", ex.Message);
        }

        [Fact]
        public void CetvrtiIgracIzIstogKluba_NeMozeDaSeDoda()
        {
            var sastav = new List<Igrac>
            {
                Napravi(1, Pozicija.Golman, "Partizan", 5),
                Napravi(2, Pozicija.Odbrana, "Partizan", 5),
                Napravi(3, Pozicija.Vezni, "Partizan", 5),
            };
            var novi = Napravi(4, Pozicija.Napad, "Partizan", 5);

            var ex = Assert.Throws<ValidacijaException>(() => PravilaSastava.ProveriDodavanje(sastav, novi, 100));
            Assert.Contains("Partizan", ex.Message);
        }

        [Fact]
        public void IgracPrekoBudzeta_NeMozeDaSeDoda()
        {
            var sastav = new List<Igrac> { Napravi(1, Pozicija.Golman, "Partizan", 95) };
            var novi = Napravi(2, Pozicija.Napad, "TSC", 9);

            var ex = Assert.Throws<ValidacijaException>(() => PravilaSastava.ProveriDodavanje(sastav, novi, 100));
            Assert.StartsWith("Nema dovoljno budžeta", ex.Message);
        }

        [Fact]
        public void IspravanIgrac_SeDodajeBezGreske()
        {
            var sastav = new List<Igrac> { Napravi(1, Pozicija.Golman, "Partizan", 5) };
            var novi = Napravi(2, Pozicija.Napad, "TSC", 9);

            var greska = Record.Exception(() => PravilaSastava.ProveriDodavanje(sastav, novi, 100));
            Assert.Null(greska);
        }
    }
}