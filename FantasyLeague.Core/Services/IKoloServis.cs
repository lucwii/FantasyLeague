using System;
using System.Collections.Generic;
using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public interface IKoloServis
    {
        List<Kolo> VratiSvaKola();
        Kolo DodajKolo(int broj, DateTime datum);
        void ObrisiKolo(int id);
        void PostaviZakljucano(int koloId, bool zakljucano);

        List<UcinakStavka> VratiUcinkeKola(int koloId);
        void SacuvajUcinke(int koloId, IEnumerable<UcinakStavka> stavke);
    }
}