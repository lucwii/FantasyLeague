using System.Collections.Generic;
using System.Linq;
using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public class RezultatUvoza
    {
        public int Dodato { get; set; }
        public int Preskoceno { get; set; }
        public List<string> Greske { get; } = new();

        public string Sazetak =>
            $"Dodato: {Dodato} · preskočeno (već postoje): {Preskoceno} · neispravnih: {Greske.Count}";
    }

    public static class UvozIgraca
    {
        public static (List<Igrac> zaDodavanje, RezultatUvoza rezultat) Pripremi(
            IReadOnlyList<IgracPodaci> ulaz, IEnumerable<Igrac> postojeci)
        {
            var rezultat = new RezultatUvoza();
            var zaDodavanje = new List<Igrac>();

            var kljucevi = postojeci.Select(Kljuc).ToHashSet();

            for (int i = 0; i < ulaz.Count; i++)
            {
                var igrac = ulaz[i].UIgraca();
                string oznaka = $"Red {i + 1} ({igrac.PunoIme.Trim()})";

                try
                {
                    ModelValidator.Proveri(igrac);
                }
                catch (ValidacijaException ex)
                {
                    rezultat.Greske.Add($"{oznaka}: {ex.Message}");
                    continue;
                }

                if (!kljucevi.Add(Kljuc(igrac)))
                {
                    rezultat.Preskoceno++;
                    continue;
                }

                zaDodavanje.Add(igrac);
            }

            return (zaDodavanje, rezultat);
        }

        private static string Kljuc(Igrac i) =>
            $"{i.Ime.Trim()}|{i.Prezime.Trim()}|{i.Klub.Trim()}".ToLowerInvariant();
    }
}