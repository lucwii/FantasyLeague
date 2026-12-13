using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FantasyLeague.Core.Models
{
    public class Liga
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Naziv { get; set; } = string.Empty;

        [Range(10, 500)]
        public decimal Budzet { get; set; } = 100m;

        public TipBodovanja SistemBodovanja { get; set; } = TipBodovanja.Klasicno;

        public List<FantasyTim> Timovi { get; set; } = new();
    }
}