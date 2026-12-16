using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FantasyLeague.Core.Models
{
    public class Igrac
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ime je obavezno.")]
        [MaxLength(50, ErrorMessage = "Ime može imati najviše 50 znakova.")]
        public string Ime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Prezime je obavezno.")]
        [MaxLength(50, ErrorMessage = "Prezime može imati najviše 50 znakova.")]
        public string Prezime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Klub je obavezan.")]
        [MaxLength(50, ErrorMessage = "Naziv kluba može imati najviše 50 znakova.")]
        public string Klub { get; set; } = string.Empty;

        public Pozicija Pozicija { get; set; }

        [Range(3.5, 15, ErrorMessage = "Cena mora biti između 3,5 i 15 miliona.")]
        public decimal Cena { get; set; }

        public List<Ucinak> Ucinci { get; set; } = new();

        public List<SastavStavka> SastavStavke { get; set; } = new();

        public string PunoIme => $"{Ime} {Prezime}";
    }
}