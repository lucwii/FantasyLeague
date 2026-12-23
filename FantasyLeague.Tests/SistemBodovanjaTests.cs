using System.Collections.Generic;
using FantasyLeague.Core.Models;
using FantasyLeague.Core.Services;
using Xunit;

namespace FantasyLeague.Tests
{
    public class SistemBodovanjaTests
    {
        private static Igrac Igrac(int id, Pozicija p) =>
            new Igrac { Id = id, Ime = "Igrač", Prezime = id.ToString(), Klub = "Klub" + id, Pozicija = p, Cena = 5 };

        [Fact]
        public void Klasicno_IgracKojiNijeIgrao_NemaBodova()
        {
            var bodovi = new KlasicnoBodovanje().Izracunaj(new Ucinak { Minuti = 0 }, Pozicija.Napad);
            Assert.Equal(0, bodovi);
        }

        [Fact]
        public void Klasicno_OdbranaSaGolomICistomMrezom_Dobija12()
        {
            var u = new Ucinak { Minuti = 90, Golovi = 1, CistaMreza = true };
            Assert.Equal(12, new KlasicnoBodovanje().Izracunaj(u, Pozicija.Odbrana)); 
        }

        [Fact]
        public void SamoGolovi_BrojiSamoGolove()
        {
            var u = new Ucinak { Minuti = 90, Golovi = 2, Asistencije = 3 };
            Assert.Equal(2, new SamoGoloviBodovanje().Izracunaj(u, Pozicija.Vezni));
        }

        [Fact]
        public void Fabrika_PraviOdgovarajucuStrategiju()
        {
            Assert.IsType<SamoGoloviBodovanje>(FabrikaBodovanja.Napravi(TipBodovanja.SamoGolovi));
            Assert.IsType<KlasicnoBodovanje>(FabrikaBodovanja.Napravi(TipBodovanja.Klasicno));
        }

        [Fact]
        public void Kapiten_DonosiDupleBodove()
        {
            var napadac = Igrac(1, Pozicija.Napad);
            var tim = new FantasyTim { Sastav = { new SastavStavka { IgracId = 1, Igrac = napadac, JeKapiten = true } } };
            var ucinci = new List<Ucinak> { new Ucinak { IgracId = 1, KoloId = 1, Minuti = 90, Golovi = 1 } };

            Assert.Equal(12, new ObracunBodova(new KlasicnoBodovanje()).BodoviTima(tim, ucinci));
        }

        [Fact]
        public void Tabela_TimoviSaIstimBodovimaDeleMesto()
        {
            var a = Igrac(1, Pozicija.Napad);
            var b = Igrac(2, Pozicija.Vezni);
            var timovi = new List<FantasyTim>
            {
                new FantasyTim { Id = 1, Naziv = "Beta", Sastav = { new SastavStavka { IgracId = 1, Igrac = a } } },
                new FantasyTim { Id = 2, Naziv = "Alfa", Sastav = { new SastavStavka { IgracId = 2, Igrac = b } } },
                new FantasyTim { Id = 3, Naziv = "Gama", Sastav = { new SastavStavka { IgracId = 2, Igrac = b } } },
            };
            var ucinci = new List<Ucinak>
            {
                new Ucinak { IgracId = 1, KoloId = 1, Minuti = 90, Golovi = 1 },
                new Ucinak { IgracId = 2, KoloId = 1, Minuti = 90 },
            };

            var tabela = new ObracunBodova(new KlasicnoBodovanje()).NapraviTabelu(timovi, ucinci, 1);

            Assert.Equal("Beta", tabela[0].NazivTima);
            Assert.Equal(1, tabela[0].Mesto);
            Assert.Equal(2, tabela[1].Mesto);
            Assert.Equal(2, tabela[2].Mesto);
        }
    }
}