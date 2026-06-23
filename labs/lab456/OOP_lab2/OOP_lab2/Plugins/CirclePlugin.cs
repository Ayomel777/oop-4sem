using System;
using System.Drawing;
using System.Xml.Linq;

namespace OOP_lab2
{
    /// <summary>
    /// Plugin for Circle figure.
    /// Handles creation, drawing, serialization.
    /// </summary>
    public class CirclePlugin : FigurePlugin
    {
        public override string Name => "Круг";
        public override Type FigureType => typeof(Circle);
        public override string[] ParameterNames =>
            new[] { "X", "Y", "Радиус" };

        public override Figure Create(int[] p) =>
            new Circle(p[0], p[1], p[2]);

        public override void Draw(Graphics g, Figure f)
        {
            var c = (Circle)f;
            g.DrawEllipse(Pens.Black,
                c.X, c.Y,
                c.Radius * 2, c.Radius * 2);
        }
        
        public override XElement Serialize(Figure figure)
        {
            var c = (Circle)figure;

            return new XElement("Figure",
                new XAttribute("type", "Circle"),
                new XElement("X", c.X),
                new XElement("Y", c.Y),
                new XElement("Radius", c.Radius)
            );
        }
        
        public override Figure Deserialize(XElement element)
        {
            int x      = int.Parse(element.Element("X").Value);
            int y      = int.Parse(element.Element("Y").Value);
            int radius = int.Parse(element.Element("Radius").Value);

            return new Circle(x, y, radius);
        }
    }
}