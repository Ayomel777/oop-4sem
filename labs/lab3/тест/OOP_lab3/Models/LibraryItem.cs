using System.Xml;

namespace OOP_lab3.Models
{
    /// <summary>
    /// Abstract base class for all items in the library catalog.
    /// Each subclass is responsible for serializing and deserializing its own fields (Visitor / self-serialization pattern).
    /// No switch/case or reflection is used to determine the type — polymorphism handles dispatch.
    /// </summary>
    public abstract class LibraryItem
    {
        /// <summary>Unique identifier of the item.</summary>
        public int Id { get; set; }

        /// <summary>Title of the publication.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Year the item was published.</summary>
        public int Year { get; set; }

        /// <summary>
        /// Returns the XML element name used as the tag when serializing this item.
        /// Each subclass returns its own distinct tag name.
        /// </summary>
        public abstract string XmlTag { get; }

        /// <summary>
        /// Returns a human-readable type label for display in the UI list.
        /// </summary>
        public abstract string TypeLabel { get; }

        /// <summary>
        /// Writes all fields of this item into the provided XmlWriter.
        /// Subclasses must call base.WriteXml() first, then write their own fields.
        /// </summary>
        public virtual void WriteXml(XmlWriter writer)
        {
            writer.WriteAttributeString("id", Id.ToString());
            writer.WriteElementString("Title", Title);
            writer.WriteElementString("Year", Year.ToString());
        }

        /// <summary>
        /// Reads all fields of this item from the provided XmlReader
        /// positioned at the opening tag of this item's element.
        /// Subclasses must call base.ReadXml() and then read their own elements.
        /// </summary>
        public virtual void ReadXml(XmlReader reader)
        {
            // Read the "id" attribute from the opening element tag
            Id = int.TryParse(reader.GetAttribute("id"), out int id) ? id : 0;

            // Advance past the opening element tag into child elements
            reader.ReadStartElement();

            Title = reader.ReadElementContentAsString("Title", "");
            Year  = reader.ReadElementContentAsInt("Year", "");
        }

        /// <summary>Returns a display string shown in the list box.</summary>
        public override string ToString() => $"[{TypeLabel}] {Title} ({Year})";
    }
}
