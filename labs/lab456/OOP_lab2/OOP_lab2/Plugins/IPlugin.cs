using System;
using System.Drawing;
using System.Xml.Linq;

namespace OOP_lab2.Plugins
{
    
    public interface IPlugin
    {
        string Name { get; }
        Type FigureType { get; }
        string[] ParameterNames { get; }
        Figure Create(int[] parameters);
        void Draw(Graphics g, Figure figure);
        
        XElement Serialize(Figure figure);
        
        Figure Deserialize(XElement element);
    }
}