namespace OOP_lab2
{
    public class Square : Figure
    {
        public int Side { get; set; }

        public Square(int x, int y, int side) : base(x, y)
        {
            Side = side;
        }
    }
}