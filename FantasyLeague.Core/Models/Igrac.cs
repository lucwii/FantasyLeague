using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FantasyLeague.Core.Models
{
    public class Igrac
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Ime { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Prezime { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Klub { get; set; } = string.Empty;

        public Pozicija Pozicija { get; set; }

        [Range(3.5, 15)]
        public decimal Cena { get; set; }

        public List<Ucinak> Ucinci { get; set; } = new();

        public List<SastavStavka> SastavStavke { get; set; } = new();

        public string PunoIme => $"{Ime} {Prezime}";
    }
}