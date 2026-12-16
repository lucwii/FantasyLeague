using System.Collections.Generic;
using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public interface IIgracServis
    {
        List<Igrac> VratiSve();
        void Dodaj(Igrac igrac);
        void Izmeni(Igrac igrac);
        void Obrisi(int id);
    }
}