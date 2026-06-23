using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace OOP_lab2
{

    public class FigureSerializer
    {
        private readonly PluginRegistry _registry;

        public FigureSerializer(PluginRegistry registry)
        {
            _registry = registry;
        }
        
        public void SaveToXml(List<Figure> figures, string path)
        {
            var root = new XElement("Figures");

            foreach (var figure in figures)
            {
                var plugin = _registry.GetByType(figure.GetType());

                if (plugin == null)
                    continue;
                
                XElement element = plugin.Serialize(figure);
                root.Add(element);
            }

            var doc = new XDocument(root);
            doc.Save(path);
        }
        
        public List<Figure> LoadFromXml(string path)
        {
            var figures = new List<Figure>();

            var doc  = XDocument.Load(path);
            var root = doc.Root;

            foreach (var element in root.Elements("Figure"))
            {
                string typeName = element.Attribute("type")?.Value;

                if (typeName == null)
                    continue;
                
                var plugin = _registry.GetByTypeName(typeName);

                if (plugin == null)
                    continue;
                Figure figure = plugin.Deserialize(element);
                figures.Add(figure);
            }

            return figures;
        }
    }
}