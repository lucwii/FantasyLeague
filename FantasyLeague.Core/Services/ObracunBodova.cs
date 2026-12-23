using System.Collections.Generic;
using System.Linq;
using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public class RedTabele
    {
        public int Mesto { get; set; }
        public int TimId { get; set; }
        public int KorisnikId { get; set; }
        public string NazivTima { get; set; } = string.Empty;
        public string Menadzer { get; set; } = string.Empty;
        public int Ukupno { get; set; }
        public int PoslednjeKolo { get; set; }
        public bool JeMojTim { get; set; }
    }

    public class StavkaBodova
    {
        public string Igrac { get; set; } = string.Empty;
        public Pozicija Pozicija { get; set; }
        public string Klub { get; set; } = string.Empty;
        public bool JeKapiten { get; set; }
        public int Bodovi { get; set; }
    }

    public class ObracunBodova
    {
        private readonly ISistemBodovanja _sistem;

        public ObracunBodova(ISistemBodovanja sistem)
        {
            _sistem = sistem;
        }

        public int BodoviIgraca(Igrac igrac, IEnumerable<Ucinak> ucinci) =>
            ucinci.Where(u => u.IgracId == igrac.Id)
                  .Sum(u => _sistem.Izracunaj(u, igrac.Pozicija));

        private int BodoviStavke(SastavStavka s, IEnumerable<Ucinak> ucinci) =>
            s.Igrac == null ? 0 : BodoviIgraca(s.Igrac, ucinci) * (s.JeKapiten ? 2 : 1);

        public int BodoviTima(FantasyTim tim, IEnumerable<Ucinak> ucinci) =>
            tim.Sastav.Sum(s => BodoviStavke(s, ucinci));

        public List<RedTabele> NapraviTabelu(IEnumerable<FantasyTim> timovi, IReadOnlyCollection<Ucinak> ucinci, int? poslednjeKoloId)
        {
            var ucinciPoslednjeg = ucinci.Where(u => u.KoloId == poslednjeKoloId).ToList();

            var redovi = timovi.Select(t => new RedTabele
            {
                TimId = t.Id,
                KorisnikId = t.KorisnikId,
                NazivTima = t.Naziv,
                Menadzer = t.Korisnik?.KorisnickoIme ?? string.Empty,
                Ukupno = BodoviTima(t, ucinci),
                PoslednjeKolo = BodoviTima(t, ucinciPoslednjeg)
            })
                .OrderByDescending(r => r.Ukupno)
                .ThenBy(r => r.NazivTima)
                .ToList();

            for (int i = 0; i < redovi.Count; i++)
                redovi[i].Mesto = i > 0 && redovi[i].Ukupno == redovi[i - 1].Ukupno
                    ? redovi[i - 1].Mesto
                    : i + 1;

            return redovi;
        }

        public List<StavkaBodova> BodoviPoIgracima(FantasyTim tim, IReadOnlyCollection<Ucinak> ucinci) =>
            tim.Sastav
               .Where(s => s.Igrac != null)
               .Select(s => new StavkaBodova
               {
                   Igrac = s.Igrac!.PunoIme,
                   Pozicija = s.Igrac.Pozicija,
                   Klub = s.Igrac.Klub,
                   JeKapiten = s.JeKapiten,
                   Bodovi = BodoviStavke(s, ucinci)
               })
               .OrderByDescending(b => b.Bodovi)
               .ThenBy(b => b.Pozicija)
               .ToList();
    }
}