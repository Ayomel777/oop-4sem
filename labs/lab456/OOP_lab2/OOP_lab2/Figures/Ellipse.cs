namespace OOP_lab2
{
    public class EllipseFigure : Figure
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public EllipseFigure(int x, int y, int width, int height) : base(x, y)
        {
            Width = width;
            Height = height;
        }
    }
}