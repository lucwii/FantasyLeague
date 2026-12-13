using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FantasyLeague.Core.Models
{
    public class Korisnik
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string KorisnickoIme { get; set; } = string.Empty;

        [Required]
        public string LozinkaHash { get; set; } = string.Empty;

        public Uloga Uloga { get; set; } = Uloga.Menadzer;

        public List<FantasyTim> Timovi { get; set; } = new();
    }
}