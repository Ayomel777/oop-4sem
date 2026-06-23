namespace OOP_lab2
{
    public class Arc : Figure
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public float StartAngle { get; set; }
        public float SweepAngle { get; set; }

        public Arc(int x, int y, int width, int height, float startAngle, float sweepAngle)
            : base(x, y)
        {
            Width = width;
            Height = height;
            StartAngle = startAngle;
            SweepAngle = sweepAngle;
        }
    }
}