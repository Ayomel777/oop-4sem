using System;
using System.Drawing;
using System.Xml.Linq;

namespace OOP_lab2
{
    public class RectanglePlugin : FigurePlugin
    {
        public override string Name => "Прямоугольник";
        public override Type FigureType => typeof(Rectangle);
        public override string[] ParameterNames =>
            new[] { "X", "Y", "Ширина", "Высота" };

        public override Figure Create(int[] p) =>
            new Rectangle(p[0], p[1], p[2], p[3]);

        public override void Draw(Graphics g, Figure f)
        {
            var r = (Rectangle)f;
            g.DrawRectangle(Pens.Black,
                r.X, r.Y, r.Width, r.Height);
        }
        
        public override XElement Serialize(Figure figure)
        {
            var r = (Rectangle)figure;

            return new XElement("Figure",
                new XAttribute("type", "Rectangle"),
                new XElement("X", r.X),
                new XElement("Y", r.Y),
                new XElement("Width", r.Width),
                new XElement("Height", r.Height)
            );
        }
        
        public override Figure Deserialize(XElement element)
        {
            int x      = int.Parse(element.Element("X").Value);
            int y      = int.Parse(element.Element("Y").Value);
            int width  = int.Parse(element.Element("Width").Value);
            int height = int.Parse(element.Element("Height").Value);

            return new Rectangle(x, y, width, height);
        }
    }
}