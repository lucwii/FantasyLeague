using System.ComponentModel.DataAnnotations;

namespace FantasyLeague.Core.Models
{
    public class Ucinak
    {
        public int Id { get; set; }

        public int IgracId { get; set; }
        public Igrac? Igrac { get; set; }

        public int KoloId { get; set; }
        public Kolo? Kolo { get; set; }

        [Range(0, 120, ErrorMessage = "Minuti moraju biti između 0 i 120.")]
        public int Minuti { get; set; }

        [Range(0, 10, ErrorMessage = "Broj golova mora biti između 0 i 10.")]
        public int Golovi { get; set; }

        [Range(0, 10, ErrorMessage = "Broj asistencija mora biti između 0 i 10.")]
        public int Asistencije { get; set; }

        public bool CistaMreza { get; set; }

        [Range(0, 2, ErrorMessage = "Igrač može imati najviše 2 žuta kartona.")]
        public int ZutiKartoni { get; set; }

        public bool CrveniKarton { get; set; }
    }
}