using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FantasyLeague.Core.Services
{
    public class PdfIzvestaj : IPdfIzvestaj
    {
        private const string TamnoPlava = "#1F3A5F";
        private const string SvetloSiva = "#F2F4F7";
        private const string MojTimBoja = "#FFF4E0";

        static PdfIzvestaj()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public void Sacuvaj(string putanja, IzvestajPodaci podaci)
        {
            Document.Create(dokument =>
            {
                dokument.Page(strana =>
                {
                    strana.Size(PageSizes.A4);
                    strana.Margin(40);
                    strana.DefaultTextStyle(t => t.FontSize(11));

                    strana.Header().Element(c => Zaglavlje(c, podaci));
                    strana.Content().PaddingVertical(16).Element(c => Sadrzaj(c, podaci));
                    strana.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Strana ");
                        t.CurrentPageNumber();
                        t.Span(" od ");
                        t.TotalPages();
                    });
                });
            }).GeneratePdf(putanja);
        }

        private static void Zaglavlje(IContainer c, IzvestajPodaci p)
        {
            c.BorderBottom(2).BorderColor(TamnoPlava).PaddingBottom(8).Column(kolona =>
            {
                kolona.Item().Text($"Izveštaj – {p.NazivLige}").FontSize(20).Bold().FontColor(TamnoPlava);
                kolona.Item().Text($"Datum: {p.Datum:dd.MM.yyyy. HH:mm}   ·   Napravio: {p.Napravio}")
                      .FontColor(Colors.Grey.Darken2);
            });
        }

        private static void Sadrzaj(IContainer c, IzvestajPodaci p)
        {
            c.Column(kolona =>
            {
                kolona.Spacing(10);

                kolona.Item().Text($"Sistem bodovanja: {p.SistemBodovanja}   ·   " +
                                   $"Završenih kola: {p.BrojZavrsenihKola}   ·   Timova: {p.Tabela.Count}");
                kolona.Item().Text(p.PravilaBodovanja).FontSize(9).FontColor(Colors.Grey.Darken2);

                kolona.Item().PaddingTop(6).Text("Tabela lige").FontSize(15).Bold();
                kolona.Item().Element(e => TabelaLige(e, p));

                if (p.NazivTima != null)
                {
                    kolona.Item().PaddingTop(10).Text($"Sastav tima: {p.NazivTima}").FontSize(15).Bold();

                    if (p.BodoviTima.Count == 0)
                        kolona.Item().Text("Tim još nema igrača.");
                    else
                        kolona.Item().Element(e => TabelaSastava(e, p));
                }
            });
        }

        private static void TabelaLige(IContainer c, IzvestajPodaci p)
        {
            c.Table(tabela =>
            {
                tabela.ColumnsDefinition(k =>
                {
                    k.ConstantColumn(35);
                    k.RelativeColumn(3);
                    k.RelativeColumn(2);
                    k.ConstantColumn(95);
                    k.ConstantColumn(65);
                });

                tabela.Header(h =>
                {
                    h.Cell().Element(Naslov).Text("#");
                    h.Cell().Element(Naslov).Text("Tim");
                    h.Cell().Element(Naslov).Text("Menadžer");
                    h.Cell().Element(Naslov).AlignRight().Text("Poslednje kolo");
                    h.Cell().Element(Naslov).AlignRight().Text("Ukupno");
                });

                for (int i = 0; i < p.Tabela.Count; i++)
                {
                    var red = p.Tabela[i];
                    string boja = red.JeMojTim ? MojTimBoja : BojaReda(i);

                    tabela.Cell().Element(e => Celija(e, boja)).Text(red.Mesto.ToString());
                    tabela.Cell().Element(e => Celija(e, boja)).Text(red.NazivTima);
                    tabela.Cell().Element(e => Celija(e, boja)).Text(red.Menadzer);
                    tabela.Cell().Element(e => Celija(e, boja)).AlignRight().Text(red.PoslednjeKolo.ToString());
                    tabela.Cell().Element(e => Celija(e, boja)).AlignRight().Text(red.Ukupno.ToString()).Bold();
                }
            });
        }

        private static void TabelaSastava(IContainer c, IzvestajPodaci p)
        {
            c.Table(tabela =>
            {
                tabela.ColumnsDefinition(k =>
                {
                    k.RelativeColumn(3);
                    k.RelativeColumn(2);
                    k.RelativeColumn(3);
                    k.ConstantColumn(65);
                });

                tabela.Header(h =>
                {
                    h.Cell().Element(Naslov).Text("Igrač");
                    h.Cell().Element(Naslov).Text("Pozicija");
                    h.Cell().Element(Naslov).Text("Klub");
                    h.Cell().Element(Naslov).AlignRight().Text("Bodovi");
                });

                for (int i = 0; i < p.BodoviTima.Count; i++)
                {
                    var s = p.BodoviTima[i];
                    string boja = BojaReda(i);

                    tabela.Cell().Element(e => Celija(e, boja)).Text(s.JeKapiten ? $"{s.Igrac} (K)" : s.Igrac);
                    tabela.Cell().Element(e => Celija(e, boja)).Text(s.Pozicija.ToString());
                    tabela.Cell().Element(e => Celija(e, boja)).Text(s.Klub);
                    tabela.Cell().Element(e => Celija(e, boja)).AlignRight().Text(s.Bodovi.ToString());
                }

                tabela.Cell().ColumnSpan(3).Element(e => Celija(e, "#FFFFFF")).Text("Ukupno (K = kapiten, dupli bodovi)").Bold();
                tabela.Cell().Element(e => Celija(e, "#FFFFFF")).AlignRight()
                      .Text(p.BodoviTima.Sum(s => s.Bodovi).ToString()).Bold();
            });
        }

        private static string BojaReda(int i) => i % 2 == 0 ? "#FFFFFF" : SvetloSiva;

        private static IContainer Naslov(IContainer c) =>
            c.Background(TamnoPlava).Padding(6).DefaultTextStyle(t => t.FontColor("#FFFFFF").Bold());

        private static IContainer Celija(IContainer c, string boja) =>
            c.Background(boja).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).Padding(6);
    }
}