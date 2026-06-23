using OOP_lab2;

namespace ExternalPlugin_Triangle
{
    
    public class Triangle : Figure
    {
       
        public int Base { get; set; }

       
        public int Height { get; set; }

        public Triangle(int x, int y, int triangleBase, int height)
            : base(x, y)
        {
            Base   = triangleBase;
            Height = height;
        }
    }
}