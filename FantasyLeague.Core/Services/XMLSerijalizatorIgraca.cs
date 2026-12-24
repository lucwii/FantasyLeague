using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace FantasyLeague.Core.Services
{
    [XmlRoot("Igraci")]
    public class IgraciXml
    {
        [XmlElement("Igrac")]
        public List<IgracPodaci> Lista { get; set; } = new();
    }

    public class XmlSerijalizatorIgraca : ISerijalizatorIgraca
    {
        private static readonly XmlSerializer Serializer = new(typeof(IgraciXml));

        public string Serijalizuj(List<IgracPodaci> igraci)
        {
            using var pisac = new Utf8StringWriter();
            Serializer.Serialize(pisac, new IgraciXml { Lista = igraci });
            return pisac.ToString();
        }

        public List<IgracPodaci> Deserijalizuj(string sadrzaj)
        {
            try
            {
                using var citac = new StringReader(sadrzaj);
                return (Serializer.Deserialize(citac) as IgraciXml)?.Lista ?? new();
            }
            catch (InvalidOperationException)
            {
                throw new ValidacijaException(
                    "Fajl nije ispravan XML ili nema očekivanu strukturu: <Igraci><Igrac>...</Igrac></Igraci>.");
            }
        }

        private class Utf8StringWriter : StringWriter
        {
            public override Encoding Encoding => new UTF8Encoding(false);
        }
    }
}