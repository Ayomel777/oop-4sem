using System;
using System.Drawing;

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
    }
}