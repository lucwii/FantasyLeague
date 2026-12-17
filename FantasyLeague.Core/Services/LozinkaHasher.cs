using System;
using System.Security.Cryptography;

namespace FantasyLeague.Core.Services
{
    public static class LozinkaHasher
    {
        private const int VelicinaSoli = 16; 
        private const int VelicinaHasha = 32;  
        private const int Iteracije = 100_000; 

        public static string Hesiraj(string lozinka)
        {
            byte[] so = RandomNumberGenerator.GetBytes(VelicinaSoli);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(lozinka, so, Iteracije, HashAlgorithmName.SHA256, VelicinaHasha);

            return $"{Iteracije}.{Convert.ToBase64String(so)}.{Convert.ToBase64String(hash)}";
        }

        public static bool Proveri(string lozinka, string sacuvaniHash)
        {
            string[] delovi = sacuvaniHash.Split('.');
            if (delovi.Length != 3 || !int.TryParse(delovi[0], out int iteracije))
                return false;

            try
            {
                byte[] so = Convert.FromBase64String(delovi[1]);
                byte[] ocekivaniHash = Convert.FromBase64String(delovi[2]);

                byte[] noviHash = Rfc2898DeriveBytes.Pbkdf2(lozinka, so, iteracije, HashAlgorithmName.SHA256, ocekivaniHash.Length);

                return CryptographicOperations.FixedTimeEquals(noviHash, ocekivaniHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}