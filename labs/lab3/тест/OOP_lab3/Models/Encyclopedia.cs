using System.Xml;

namespace OOP_lab3.Models
{
    /// <summary>
    /// Represents an encyclopedia volume or set.
    /// Extends Book with Volume and Edition fields.
    /// </summary>
    public class Encyclopedia : Book
    {
        public override string XmlTag    => "Encyclopedia";
        public override string TypeLabel => "Encyclopedia";

        public int    Volume  { get; set; }
        public string Edition { get; set; } = string.Empty;

        public override void WriteXml(XmlWriter writer)
        {
            base.WriteXml(writer);
            writer.WriteElementString("Volume",  Volume.ToString());
            writer.WriteElementString("Edition", Edition);
        }

        public override void ReadXml(XmlReader reader)
        {
            base.ReadXml(reader);
            Volume  = reader.ReadElementContentAsInt("Volume", "");
            Edition = reader.ReadElementContentAsString("Edition", "");
        }
    }
}
