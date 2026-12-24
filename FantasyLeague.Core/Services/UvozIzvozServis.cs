using System.IO;
using System.Linq;
using System.Text;

namespace FantasyLeague.Core.Services
{
    public interface IUvozIzvozServis
    {
        int Izvezi(string putanja);
        RezultatUvoza Uvezi(string putanja);
    }

    public class UvozIzvozServis : IUvozIzvozServis
    {
        private readonly IIgracServis _igracServis;

        public UvozIzvozServis(IIgracServis igracServis)
        {
            _igracServis = igracServis;
        }

        public static ISerijalizatorIgraca SerijalizatorZa(string putanja) =>
            Path.GetExtension(putanja).ToLowerInvariant() switch
            {
                ".json" => new JsonSerijalizatorIgraca(),
                ".xml" => new XmlSerijalizatorIgraca(),
                _ => throw new ValidacijaException("Podržani su samo .json i .xml fajlovi.")
            };

        public int Izvezi(string putanja)
        {
            var serijalizator = SerijalizatorZa(putanja);

            var podaci = _igracServis.VratiSve()
                                     .OrderBy(i => i.Pozicija)
                                     .ThenBy(i => i.Prezime)
                                     .Select(IgracPodaci.Iz)
                                     .ToList();

            File.WriteAllText(putanja, serijalizator.Serijalizuj(podaci), new UTF8Encoding(false));
            return podaci.Count;
        }

        public RezultatUvoza Uvezi(string putanja)
        {
            var serijalizator = SerijalizatorZa(putanja);
            var ulaz = serijalizator.Deserijalizuj(File.ReadAllText(putanja));

            if (ulaz.Count == 0)
                throw new ValidacijaException("Fajl ne sadrži nijednog igrača.");

            var (zaDodavanje, rezultat) = UvozIgraca.Pripremi(ulaz, _igracServis.VratiSve());

            foreach (var igrac in zaDodavanje)
                _igracServis.Dodaj(igrac);

            rezultat.Dodato = zaDodavanje.Count;
            return rezultat;
        }
    }
}