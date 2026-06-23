using System.Xml;

namespace OOP_lab3.Models
{
    /// <summary>
    /// Represents a peer-reviewed scientific journal.
    /// Extends Magazine with ImpactFactor and ResearchField.
    /// </summary>
    public class ScientificJournal : Magazine
    {
        public override string XmlTag    => "ScientificJournal";
        public override string TypeLabel => "Scientific Journal";

        public double ImpactFactor   { get; set; }
        public string ResearchField  { get; set; } = string.Empty;

        public override void WriteXml(XmlWriter writer)
        {
            base.WriteXml(writer);
            writer.WriteElementString("ImpactFactor",  ImpactFactor.ToString(System.Globalization.CultureInfo.InvariantCulture));
            writer.WriteElementString("ResearchField", ResearchField);
        }

        public override void ReadXml(XmlReader reader)
        {
            base.ReadXml(reader);
            ImpactFactor  = double.Parse(
                reader.ReadElementContentAsString("ImpactFactor", ""),
                System.Globalization.CultureInfo.InvariantCulture);
            ResearchField = reader.ReadElementContentAsString("ResearchField", "");
        }
    }
}
