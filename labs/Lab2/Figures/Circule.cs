namespace OOP_lab2
{
    public class Circle : Figure
    {
        public int Radius { get; set; }

        public Circle(int x, int y, int radius) : base(x, y)
        {
            Radius = radius;
        }
    }
}