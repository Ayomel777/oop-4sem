namespace OOP_lab2
{
    public class Ellipse : Figure
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public Ellipse(int x, int y, int width, int height) : base(x, y)
        {
            Width = width;
            Height = height;
        }
    }
}