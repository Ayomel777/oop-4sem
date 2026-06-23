using System;
using System.Drawing;

namespace OOP_lab2
{
    public class RectanglePlugin : FigurePlugin
    {
        public override string Name => "Прямоугольник";
        public override Type FigureType => typeof(Rectangle);
        public override string[] ParameterNames => new[] { "X", "Y", "Ширина", "Высота" };

        public override Figure Create(int[] p) => new Rectangle(p[0], p[1], p[2], p[3]);

        public override void Draw(Graphics g, Figure f)
        {
            var r = (Rectangle)f;
            g.DrawRectangle(Pens.Black, r.X, r.Y, r.Width, r.Height);
        }
    }
}