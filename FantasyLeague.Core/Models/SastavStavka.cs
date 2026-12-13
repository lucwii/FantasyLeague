namespace FantasyLeague.Core.Models
{
    public class SastavStavka
    {
        public int Id { get; set; }

        public int FantasyTimId { get; set; }
        public FantasyTim? FantasyTim { get; set; }

        public int IgracId { get; set; }
        public Igrac? Igrac { get; set; }

        public bool JeKapiten { get; set; }
    }
}