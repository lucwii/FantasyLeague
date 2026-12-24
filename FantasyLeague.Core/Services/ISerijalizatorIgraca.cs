using System.Collections.Generic;

namespace FantasyLeague.Core.Services
{
    public interface ISerijalizatorIgraca
    {
        string Serijalizuj(List<IgracPodaci> igraci);
        List<IgracPodaci> Deserijalizuj(string sadrzaj);
    }
}