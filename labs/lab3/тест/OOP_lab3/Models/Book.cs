using System.Xml;

namespace OOP_lab3.Models
{
    /// <summary>
    /// Represents a book in the library catalog.
    /// Adds Author, Publisher, and PageCount to the base fields.
    /// </summary>
    public class Book : LibraryItem
    {
        public override string XmlTag    => "Book";
        public override string TypeLabel => "Book";

        public string Author    { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public int    PageCount { get; set; }

        public override void WriteXml(XmlWriter writer)
        {
            base.WriteXml(writer);
            writer.WriteElementString("Author",    Author);
            writer.WriteElementString("Publisher", Publisher);
            writer.WriteElementString("PageCount", PageCount.ToString());
        }

        public override void ReadXml(XmlReader reader)
        {
            base.ReadXml(reader);
            Author    = reader.ReadElementContentAsString("Author",    "");
            Publisher = reader.ReadElementContentAsString("Publisher", "");
            PageCount = reader.ReadElementContentAsInt("PageCount", "");
        }
    }
}
