using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FantasyLeague.Core.Models
{
    public class FantasyTim
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv tima je obavezan.")]
        [MaxLength(60, ErrorMessage = "Naziv tima može imati najviše 60 znakova.")]
        public string Naziv { get; set; } = string.Empty;

        public int KorisnikId { get; set; }
        public Korisnik? Korisnik { get; set; }

        public int LigaId { get; set; }
        public Liga? Liga { get; set; }

        public List<SastavStavka> Sastav { get; set; } = new();
    }
}