using System;
using System.IO;
using System.Text;
using FantasyLeague.Core.Services;
using Xunit;

namespace FantasyLeague.Tests
{
    public class PdfIzvestajTests
    {
        [Fact]
        public void Sacuvaj_PraviIspravanPdfFajl()
        {
            var putanja = Path.Combine(Path.GetTempPath(), $"test_{Guid.NewGuid()}.pdf");
            var podaci = new IzvestajPodaci
            {
                NazivLige = "Liga drugara",
                Napravio = "admin",
                Datum = DateTime.Now,
                Tabela = { new RedTabele { Mesto = 1, NazivTima = "Đorđev tim", Ukupno = 10 } }
            };

            try
            {
                new PdfIzvestaj().Sacuvaj(putanja, podaci);

                var bajtovi = File.ReadAllBytes(putanja);
                Assert.Equal("%PDF", Encoding.ASCII.GetString(bajtovi, 0, 4));
            }
            finally
            {
                File.Delete(putanja);
            }
        }
    }
}