using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FantasyLeague.Core.Models
{
    public class Kolo
    {
        public int Id { get; set; }

        [Range(1, 50, ErrorMessage = "Broj kola mora biti između 1 i 50.")]
        public int Broj { get; set; }

        public DateTime Datum { get; set; }

        public bool Zakljucano { get; set; }

        public List<Ucinak> Ucinci { get; set; } = new();

        public string Prikaz => $"{Broj}. kolo ({Datum:dd.MM.yyyy})" + (Zakljucano ? " – zaključano" : "");
    }
}