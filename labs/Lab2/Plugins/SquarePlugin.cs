using System;
using System.Drawing;

namespace OOP_lab2
{
    public class SquarePlugin : FigurePlugin
    {
        public override string Name => "Квадрат";
        public override Type FigureType => typeof(Square);
        public override string[] ParameterNames => new[] { "X", "Y", "Сторона" };

        public override Figure Create(int[] p) => new Square(p[0], p[1], p[2]);

        public override void Draw(Graphics g, Figure f)
        {
            var s = (Square)f;
            g.DrawRectangle(Pens.Black, s.X, s.Y, s.Side, s.Side);
        }
    }
}