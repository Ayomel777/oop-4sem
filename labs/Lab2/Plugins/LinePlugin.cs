using System;
using System.Drawing;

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
    }
}