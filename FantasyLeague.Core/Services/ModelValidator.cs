using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace FantasyLeague.Core.Services
{
    public static class ModelValidator
    {
        public static void Proveri(object objekat)
        {
            var greske = new List<ValidationResult>();
            var kontekst = new ValidationContext(objekat);

            if (!Validator.TryValidateObject(objekat, kontekst, greske, validateAllProperties: true))
                throw new ValidacijaException(string.Join("\n", greske.Select(g => g.ErrorMessage)));
        }
    }
}