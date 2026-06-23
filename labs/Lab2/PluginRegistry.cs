using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;

namespace OOP_lab2
{
    public class PluginRegistry
    {
        private readonly Dictionary<string, FigurePlugin> _byName
            = new Dictionary<string, FigurePlugin>();
        private readonly Dictionary<Type, FigurePlugin> _byType
            = new Dictionary<Type, FigurePlugin>();

        public PluginRegistry()
        {
            var pluginTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => t.IsSubclassOf(typeof(FigurePlugin)) && !t.IsAbstract);

            foreach (var type in pluginTypes)
            {
                var plugin = (FigurePlugin)Activator.CreateInstance(type);
                _byName[plugin.Name] = plugin;
                _byType[plugin.FigureType] = plugin;
            }
        }

        public IEnumerable<string> GetAvailableNames() => _byName.Keys;

        public FigurePlugin GetByName(string name) => _byName[name];

        public void DrawFigure(Graphics g, Figure figure)
        {
            if (_byType.TryGetValue(figure.GetType(), out var plugin))
                plugin.Draw(g, figure);
        }
    }
}