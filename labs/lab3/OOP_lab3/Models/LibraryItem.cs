using System.Xml;

namespace OOP_lab3.Models
{
    /// Abstract base class for all items in the library catalog
    public abstract class LibraryItem
    {
        ///Unique identifier of the item
        public int Id { get; set; }

        ///Title of the publication
        public string Title { get; set; } = string.Empty;

        ///Year the item was published
        public int Year { get; set; }

        /// Returns the XML element name used as the tag when serializing this item.
        public abstract string XmlTag { get; }

        /// Returns a human-readable type label for display in the UI list.
        public abstract string TypeLabel { get; }

        /// Writes all fields of this item into the provided XmlWriter.
        public virtual void WriteXml(XmlWriter writer)
        {
            writer.WriteAttributeString("id", Id.ToString());
            writer.WriteElementString("Title", Title);
            writer.WriteElementString("Year", Year.ToString());
        }

        /// Reads all fields of this item from the provided XmlReader positioned at the opening tag of this item's element
        public virtual void ReadXml(XmlReader reader)
        {
            /// Read the "id" attribute from the opening element tag
            Id = int.TryParse(reader.GetAttribute("id"), out int id) ? id : 0;

            /// Advance past the opening element tag into child elements
            reader.ReadStartElement();

            Title = reader.ReadElementContentAsString("Title", "");
            Year  = reader.ReadElementContentAsInt("Year", "");
        }

        ///Returns a display string shown in the list box
        public override string ToString() => $"[{TypeLabel}] {Title} ({Year})";
    }
}
