using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using OOP_lab2.Plugins;

namespace OOP_lab2
{
    public class ProcessingRegistry
    {
        private readonly List<IProcessingPlugin> _plugins = new();

        public List<string> LoadLog { get; } = new();

        public IReadOnlyList<IProcessingPlugin> Plugins => _plugins;

        public ProcessingRegistry()
        {
            LoadProcessingPlugins();
        }
        
        private void LoadProcessingPlugins()
        {
            string folder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "plugins");

            if (!Directory.Exists(folder))
            {
                LoadLog.Add("[Processing] Plugins folder not found");
                return;
            }

            var dlls = Directory.GetFiles(folder, "*.dll");

            foreach (var dll in dlls)
            {
                try
                {
                    var assembly = Assembly.LoadFrom(dll);

                    var types = assembly.GetTypes()
                        .Where(t => !t.IsAbstract &&
                                    typeof(IProcessingPlugin)
                                        .IsAssignableFrom(t));

                    foreach (var type in types)
                    {
                        var plugin = (IProcessingPlugin)
                            Activator.CreateInstance(type)!;

                        _plugins.Add(plugin);
                        LoadLog.Add(
                            $"[Processing] Loaded: {plugin.Name}");
                    }
                }
                catch (Exception ex)
                {
                    LoadLog.Add(
                        $"[Processing] Error {Path.GetFileName(dll)}: " +
                        $"{ex.Message}");
                }
            }

            if (_plugins.Count == 0)
                LoadLog.Add("[Processing] No processing plugins found");
        }
    }
}