using System;
using System.Drawing;

namespace OOP_lab2
{
    public abstract class FigurePlugin
    {
        public abstract string Name { get; }
        public abstract Type FigureType { get; }
        public abstract string[] ParameterNames { get; }
        public abstract Figure Create(int[] parameters);
        public abstract void Draw(Graphics g, Figure figure);
    }
}