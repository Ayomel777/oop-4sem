using System;
using System.Drawing;

namespace OOP_lab2
{
    public class EllipsePlugin : FigurePlugin
    {
        public override string Name => "Эллипс";
        public override Type FigureType => typeof(Ellipse);
        public override string[] ParameterNames => new[] { "X", "Y", "Ширина", "Высота" };

        public override Figure Create(int[] p) => new Ellipse(p[0], p[1], p[2], p[3]);

        public override void Draw(Graphics g, Figure f)
        {
            var e = (Ellipse)f;
            g.DrawEllipse(Pens.Black, e.X, e.Y, e.Width, e.Height);
        }
    }
}