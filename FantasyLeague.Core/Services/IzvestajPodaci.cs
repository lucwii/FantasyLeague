using System;
using System.Collections.Generic;

namespace FantasyLeague.Core.Services
{
    public class IzvestajPodaci
    {
        public string NazivLige { get; set; } = string.Empty;
        public string Napravio { get; set; } = string.Empty;
        public DateTime Datum { get; set; }

        public string SistemBodovanja { get; set; } = string.Empty;
        public string PravilaBodovanja { get; set; } = string.Empty;
        public int BrojZavrsenihKola { get; set; }

        public List<RedTabele> Tabela { get; set; } = new();

        public string? NazivTima { get; set; }
        public List<StavkaBodova> BodoviTima { get; set; } = new();
    }

    public interface IPdfIzvestaj
    {
        void Sacuvaj(string putanja, IzvestajPodaci podaci);
    }
}