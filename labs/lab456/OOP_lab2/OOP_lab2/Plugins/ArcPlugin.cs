using System;
using System.Drawing;
using System.Xml.Linq;

namespace OOP_lab2
{
    public class ArcPlugin : FigurePlugin
    {
        public override string Name => "Дуга";
        public override Type FigureType => typeof(Arc);
        public override string[] ParameterNames =>
            new[] { "X", "Y", "Ширина", "Высота", "Начальный угол", "Угол дуги" };

        public override Figure Create(int[] p) =>
            new Arc(p[0], p[1], p[2], p[3], p[4], p[5]);

        public override void Draw(Graphics g, Figure f)
        {
            var a = (Arc)f;
            g.DrawArc(Pens.Black, a.X, a.Y, a.Width, a.Height, a.StartAngle, a.SweepAngle);
        }
        public override XElement Serialize(Figure figure)
        {
            var c = (Arc)figure;

            return new XElement("Figure",
                new XAttribute("type", "Arc"),
                new XElement("X", c.X),
                new XElement("Y", c.Y),
                new XElement("Width", c.Width),
                new XElement("Height", c.Height),
                new XElement("StartAngle", c.StartAngle),
                new XElement("SweepAngle", c.SweepAngle)
            );
        }
        public override Figure Deserialize(XElement element)
        {
            int x      = int.Parse(element.Element("X").Value);
            int y      = int.Parse(element.Element("Y").Value);
            int width  = int.Parse(element.Element("Width").Value);
            int height = int.Parse(element.Element("Height").Value);
            int startAngle = int.Parse(element.Element("StartAngle").Value);
            int sweepAngle = int.Parse(element.Element("SweepAngle").Value);

            return new Arc(x, y, width, height, startAngle, sweepAngle);
        }
    }
}