using System;

namespace FantasyLeague.Core.Services
{
    public class ValidacijaException : Exception
    {
        public ValidacijaException(string poruka) : base(poruka) { }
    }
}