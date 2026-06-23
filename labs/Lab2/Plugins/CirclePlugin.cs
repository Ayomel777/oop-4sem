using System;
using System.Drawing;

namespace OOP_lab2
{
    public class CirclePlugin : FigurePlugin
    {
        public override string Name => "Круг";
        public override Type FigureType => typeof(Circle);
        public override string[] ParameterNames => new[] { "X", "Y", "Радиус" };

        public override Figure Create(int[] p) => new Circle(p[0], p[1], p[2]);

        public override void Draw(Graphics g, Figure f)
        {
            var c = (Circle)f;
            g.DrawEllipse(Pens.Black, c.X, c.Y, c.Radius * 2, c.Radius * 2);
        }
    }
}