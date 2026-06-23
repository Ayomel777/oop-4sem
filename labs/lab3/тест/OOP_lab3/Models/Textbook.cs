using System.Xml;

namespace OOP_lab3.Models
{
    /// <summary>
    /// Represents an academic textbook.
    /// Extends Book with Subject and EducationLevel fields.
    /// Demonstrates a second level of inheritance in the hierarchy.
    /// </summary>
    public class Textbook : Book
    {
        public override string XmlTag    => "Textbook";
        public override string TypeLabel => "Textbook";

        public string Subject        { get; set; } = string.Empty;
        public string EducationLevel { get; set; } = string.Empty;

        public override void WriteXml(XmlWriter writer)
        {
            base.WriteXml(writer);   // writes Book fields (which writes LibraryItem fields)
            writer.WriteElementString("Subject",        Subject);
            writer.WriteElementString("EducationLevel", EducationLevel);
        }

        public override void ReadXml(XmlReader reader)
        {
            base.ReadXml(reader);   // reads Book fields (which reads LibraryItem fields)
            Subject        = reader.ReadElementContentAsString("Subject",        "");
            EducationLevel = reader.ReadElementContentAsString("EducationLevel", "");
        }
    }
}
