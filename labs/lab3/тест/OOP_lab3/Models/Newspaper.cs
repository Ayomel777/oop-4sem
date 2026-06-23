using System.Xml;

namespace OOP_lab3.Models
{
    /// <summary>
    /// Represents a newspaper edition.
    /// Adds PublicationDate and Circulation to the base fields.
    /// </summary>
    public class Newspaper : LibraryItem
    {
        public override string XmlTag    => "Newspaper";
        public override string TypeLabel => "Newspaper";

        public string PublicationDate { get; set; } = string.Empty;
        public int    Circulation     { get; set; }

        public override void WriteXml(XmlWriter writer)
        {
            base.WriteXml(writer);
            writer.WriteElementString("PublicationDate", PublicationDate);
            writer.WriteElementString("Circulation",     Circulation.ToString());
        }

        public override void ReadXml(XmlReader reader)
        {
            base.ReadXml(reader);
            PublicationDate = reader.ReadElementContentAsString("PublicationDate", "");
            Circulation     = reader.ReadElementContentAsInt("Circulation", "");
        }
    }
}
