using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using OOP_lab3.Models;

namespace OOP_lab3.Serialization
{
    /// Format example:
    /// <![CDATA[
    /// <Library>
    ///   <Book id="1">
    ///     <Title>Clean Code</Title>
    ///     <Year>2008</Year>
    ///     <Author>Robert C. Martin</Author>
    ///     <Publisher>Prentice Hall</Publisher>
    ///     <PageCount>431</PageCount>
    ///   </Book>
    ///   <Magazine id="2"> ... </Magazine>
    /// </Library>
    /// ]]>
    public class XmlCatalogSerializer
    {
        /// Serializes the entire list of items to an XML file.
        /// Each item serializes itself via its overridden WriteXml() method.
        public void Save(IEnumerable<LibraryItem> items, string filePath)
        {
            var settings = new XmlWriterSettings { Indent = true };
            using var writer = XmlWriter.Create(filePath, settings);

            writer.WriteStartDocument();
            writer.WriteStartElement("Library");

            foreach (var item in items)
            {
                // Element name comes from the item itself — no type switch needed
                writer.WriteStartElement(item.XmlTag);
                item.WriteXml(writer);
                writer.WriteEndElement();
            }

            writer.WriteEndElement(); // </Library>
            writer.WriteEndDocument();
        }

        /// Deserializes a list of LibraryItem objects from the XML file
        public List<LibraryItem> Load(string filePath)
        {
            var result = new List<LibraryItem>();

            // Parse the whole file into an in-memory tree — safe for catalog-sized files
            XDocument doc = XDocument.Load(filePath);

            if (doc.Root == null) return result;

            foreach (XElement el in doc.Root.Elements())
            {
                // The element's local name IS the type tag (e.g. "Book", "Textbook")
                string tag = el.Name.LocalName;

                LibraryItem? item = ItemFactory.Create(tag);
                if (item == null) continue; // unknown tag — skip

                // Create a fresh forward-only reader positioned ON the element's
                // opening tag, so ReadXml() receives the cursor in the expected state.
                using XmlReader sub = el.CreateReader();
                sub.MoveToContent(); // advance to the element node itself

                // The item reads its own fields — polymorphism, no switch needed
                item.ReadXml(sub);

                result.Add(item);
            }

            return result;
        }
    }
}
