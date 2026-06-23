using System;
using System.Drawing;
using System.Xml.Linq;

namespace OOP_lab2
{
    public class EllipsePlugin : FigurePlugin
    {
        public override string Name => "Эллипс";
        public override Type FigureType => typeof(EllipseFigure);
        public override string[] ParameterNames => new[] { "X", "Y", "Ширина", "Высота" };

        public override Figure Create(int[] p) => new EllipseFigure(p[0], p[1], p[2], p[3]);

        public override void Draw(Graphics g, Figure f)
        {
            var e = (EllipseFigure)f;
            g.DrawEllipse(Pens.Black, e.X, e.Y, e.Width, e.Height);
        }
        public override XElement Serialize(Figure figure)
        {
            var c = (EllipseFigure)figure;

            return new XElement("Figure",
                new XAttribute("type", "Ellipse"),
                new XElement("X", c.X),
                new XElement("Y", c.Y),
                new XElement("Width", c.Width),
                new XElement("Height", c.Height)
            );
        }
        
        public override Figure Deserialize(XElement element)
        {
            int x      = int.Parse(element.Element("X").Value);
            int y      = int.Parse(element.Element("Y").Value);
            int width = int.Parse(element.Element("Width").Value);
            int height = int.Parse(element.Element("Height").Value);

            return new EllipseFigure(x, y, width, height);
        }
    }
    
}