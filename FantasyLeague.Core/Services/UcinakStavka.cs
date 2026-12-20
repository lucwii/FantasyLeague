using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public class UcinakStavka
    {
        public int IgracId { get; set; }
        public string Igrac { get; set; } = string.Empty;
        public string Klub { get; set; } = string.Empty;
        public Pozicija Pozicija { get; set; }

        public int Minuti { get; set; }
        public int Golovi { get; set; }
        public int Asistencije { get; set; }
        public bool CistaMreza { get; set; }
        public int ZutiKartoni { get; set; }
        public bool CrveniKarton { get; set; }

        public bool JePrazna =>
            Minuti == 0 && Golovi == 0 && Asistencije == 0 &&
            ZutiKartoni == 0 && !CrveniKarton && !CistaMreza;

        public void ProveriPravila()
        {
            if (Minuti == 0 && !JePrazna)
                throw new ValidacijaException(
                    $"{Igrac}: igrač koji nije igrao (0 minuta) ne može imati golove, asistencije, kartone ni čistu mrežu.");
        }
    }
}