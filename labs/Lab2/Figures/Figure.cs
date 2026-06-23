using System.Drawing;

namespace OOP_lab2;

public abstract class Figure
{
    public int X { get; set; }
    public int Y { get; set; }
    
    public Figure(int x, int y)
    {
        this.X= x;
        this.Y = y;
    }
}