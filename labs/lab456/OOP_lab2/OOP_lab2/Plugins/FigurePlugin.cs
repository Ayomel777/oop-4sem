using System;
using System.Drawing;
using System.Xml.Linq;
using OOP_lab2.Plugins;

namespace OOP_lab2
{

    public abstract class FigurePlugin : IPlugin
    {
        public abstract string Name { get; }
        public abstract Type FigureType { get; }
        public abstract string[] ParameterNames { get; }
        public abstract Figure Create(int[] parameters);
        public abstract void Draw(Graphics g, Figure figure);
        public abstract XElement Serialize(Figure figure);
        public abstract Figure Deserialize(XElement element);
    }
}