using System;
using System.Drawing;
using System.Xml.Linq;

namespace OOP_lab2
{
    public class LinePlugin : FigurePlugin
    {
        public override string Name => "Линия";
        public override Type FigureType => typeof(Line);
        public override string[] ParameterNames => new[] { "X1", "Y1", "X2", "Y2" };

        public override Figure Create(int[] p) => new Line(p[0], p[1], p[2], p[3]);

        public override void Draw(Graphics g, Figure f)
        {
            var l = (Line)f;
            g.DrawLine(Pens.Black, l.X, l.Y, l.X2, l.Y2);
        }
        public override XElement Serialize(Figure figure)
        {
            var c = (Line)figure;

            return new XElement("Figure",
                new XAttribute("type", "Line"),
                new XElement("X", c.X),
                new XElement("Y", c.Y),
                new XElement("X2", c.X2),
                new XElement("Y2", c.Y2)
            );
        }
        
        public override Figure Deserialize(XElement element)
        {
            int x      = int.Parse(element.Element("X").Value);
            int y      = int.Parse(element.Element("Y").Value);
            int x2      = int.Parse(element.Element("X2").Value);
            int y2     = int.Parse(element.Element("Y2").Value);

            return new Line(x, y,x2,y2);
        }
    }
}