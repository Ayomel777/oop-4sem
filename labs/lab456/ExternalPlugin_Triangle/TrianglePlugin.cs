using System;
using System.Drawing;
using OOP_lab2.Plugins;
using OOP_lab2;
using System.Xml.Linq;

namespace ExternalPlugin_Triangle
{
    
    public class TrianglePlugin : IPlugin
    {
        public string Name => "Треугольник";

        public Type FigureType => typeof(Triangle);

        public string[] ParameterNames =>
            new[] { "X", "Y", "Основание", "Высота" };

      
        public Figure Create(int[] p) =>
            new Triangle(p[0], p[1], p[2], p[3]);

  
        public void Draw(Graphics g, Figure figure)
        {
            var t = (Triangle)figure;

      
            var points = new Point[]
            {
                new Point(t.X,              t.Y + t.Height), // bottom left
                new Point(t.X + t.Base,     t.Y + t.Height), // bottom right
                new Point(t.X + t.Base / 2, t.Y)             // top center
            };

            
            using var pen = new Pen(Color.DarkGreen, 2);
            g.DrawPolygon(pen, points);
        }
        public XElement Serialize(Figure figure)
        {
            var c = (Triangle)figure;

            return new XElement("Figure",
                new XAttribute("type", "Triangle"),
                new XElement("X", c.X),
                new XElement("Y", c.Y),
                new XElement("Base", c.Base),
                new XElement("Height", c.Height)
            );
        }
        public Figure Deserialize(XElement element)
        {
            int x      = int.Parse(element.Element("X").Value);
            int y      = int.Parse(element.Element("Y").Value);
            int bas = int.Parse(element.Element("Base").Value);
            int height = int.Parse(element.Element("Height").Value);

            return new Triangle(x, y, bas, height);
        }
        
        
    }
}