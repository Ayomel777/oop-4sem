using System.Xml;

namespace OOP_lab3.Models
{
    /// Represents an academic textbook
    public class Textbook : Book
    {
        public override string XmlTag    => "Textbook";
        public override string TypeLabel => "Textbook";

        public string Subject        { get; set; } = string.Empty;
        public string EducationLevel { get; set; } = string.Empty;

        public override void WriteXml(XmlWriter writer)
        {
            base.WriteXml(writer);  
            writer.WriteElementString("Subject",        Subject);
            writer.WriteElementString("EducationLevel", EducationLevel);
        }

        public override void ReadXml(XmlReader reader)
        {
            base.ReadXml(reader); 
            Subject        = reader.ReadElementContentAsString("Subject",        "");
            EducationLevel = reader.ReadElementContentAsString("EducationLevel", "");
        }
    }
}
