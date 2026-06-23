using System.Xml;

namespace OOP_lab3.Models
{
    /// Represents an encyclopedia volume or set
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
