using System;
using FantasyLeague.Core.Models;

namespace FantasyLeague.Core.Services
{
    public interface ISesija
    {
        Korisnik? TrenutniKorisnik { get; }
        bool JePrijavljen { get; }
        bool JeAdmin { get; }
        void Prijavi(Korisnik korisnik);
        void Odjavi();
    }

    public sealed class Sesija : ISesija
    {
        private static readonly Lazy<Sesija> _instanca = new Lazy<Sesija>(() => new Sesija());

        public static Sesija Instance => _instanca.Value;

        private Sesija() { }

        public Korisnik? TrenutniKorisnik { get; private set; }

        public bool JePrijavljen => TrenutniKorisnik != null;

        public bool JeAdmin => TrenutniKorisnik?.Uloga == Uloga.Admin;

        public void Prijavi(Korisnik korisnik) => TrenutniKorisnik = korisnik;

        public void Odjavi() => TrenutniKorisnik = null;
    }
}