using System;
using System.Drawing;
using System.Xml.Linq;

namespace OOP_lab2
{
    public class SquarePlugin : FigurePlugin
    {
        public override string Name => "Квадрат";
        public override Type FigureType => typeof(Square);
        public override string[] ParameterNames =>
            new[] { "X", "Y", "Сторона" };

        public override Figure Create(int[] p) =>
            new Square(p[0], p[1], p[2]);

        public override void Draw(Graphics g, Figure f)
        {
            var s = (Square)f;
            g.DrawRectangle(Pens.Black,
                s.X, s.Y, s.Side, s.Side);
        }

        public override XElement Serialize(Figure figure)
        {
            var s = (Square)figure;

            return new XElement("Figure",
                new XAttribute("type", "Square"),
                new XElement("X", s.X),
                new XElement("Y", s.Y),
                new XElement("Side", s.Side)
            );
        }

        public override Figure Deserialize(XElement element)
        {
            int x    = int.Parse(element.Element("X").Value);
            int y    = int.Parse(element.Element("Y").Value);
            int side = int.Parse(element.Element("Side").Value);

            return new Square(x, y, side);
        }
    }
}