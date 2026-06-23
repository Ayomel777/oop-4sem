using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Lab1
{
    public class Ellipse : Shape
    {
        protected int x;
        protected int y;
        protected int width;
        protected int height;

        public Ellipse(int x, int y, int width, int height)
        {
            this.width = width;
            this.height = height;
        }

        public override void Draw(Graphics g)
        {
            g.DrawEllipse(new Pen(Color.Black), this.x, this.y, this.width, this.height);
        }
    }
}
