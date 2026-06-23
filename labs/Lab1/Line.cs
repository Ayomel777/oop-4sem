using System.Drawing;

namespace Lab1
{
    public class Line : Shape
    {
        private int x1;
        private int y1;
        private int x2;
        private int y2;
        
        public Line(int x1,int y1, int x2, int y2)
        {
            this.x1 = x1;
            this.y1 = y1;
            this.x2 = x2;
            this.y2 = y2;
        }

        public override void Draw(Graphics g)
        {
            g.DrawLine(new Pen(Color.Black), this.x1, this.y1, this.x2, this.y2);
        }
        
    }
}
