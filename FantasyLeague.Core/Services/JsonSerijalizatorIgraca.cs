using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FantasyLeague.Core.Services
{
    public class JsonSerijalizatorIgraca : ISerijalizatorIgraca
    {
        private static readonly JsonSerializerOptions Opcije = new()
        {
            WriteIndented = true,                          
            PropertyNameCaseInsensitive = true,                 
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };

        public string Serijalizuj(List<IgracPodaci> igraci) =>
            JsonSerializer.Serialize(igraci, Opcije);

        public List<IgracPodaci> Deserijalizuj(string sadrzaj)
        {
            try
            {
                return JsonSerializer.Deserialize<List<IgracPodaci>>(sadrzaj, Opcije) ?? new();
            }
            catch (JsonException ex)
            {
                throw new ValidacijaException(
                    $"Fajl nije ispravan JSON (greška oko reda {(ex.LineNumber ?? 0) + 1}). " +
                    "Očekuje se lista igrača: [ {\"Ime\": ..., \"Prezime\": ..., \"Klub\": ..., \"Pozicija\": ..., \"Cena\": ...} ]");
            }
        }
    }
}