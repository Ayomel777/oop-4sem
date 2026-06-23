using System.Xml;

namespace OOP_lab3.Models
{
    /// Represents a periodical magazine
    public class Magazine : LibraryItem
    {
        public override string XmlTag    => "Magazine";
        public override string TypeLabel => "Magazine";

        public int    IssueNumber { get; set; }
        public string Topic       { get; set; } = string.Empty;

        public override void WriteXml(XmlWriter writer)
        {
            base.WriteXml(writer);
            writer.WriteElementString("IssueNumber", IssueNumber.ToString());
            writer.WriteElementString("Topic",       Topic);
        }

        public override void ReadXml(XmlReader reader)
        {
            base.ReadXml(reader);
            IssueNumber = reader.ReadElementContentAsInt("IssueNumber", "");
            Topic       = reader.ReadElementContentAsString("Topic",    "");
        }
    }
}
