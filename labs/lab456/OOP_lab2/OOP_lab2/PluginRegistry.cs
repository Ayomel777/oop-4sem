using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using OOP_lab2.Plugins;

namespace OOP_lab2
{
    public class PluginRegistry
    {
        private readonly Dictionary<string, IPlugin> _byName
            = new Dictionary<string, IPlugin>();
        
        private readonly Dictionary<Type, IPlugin> _byType
            = new Dictionary<Type, IPlugin>();
        private readonly string _pluginsFolder;
        
        public List<string> LoadLog { get; } = new List<string>();
        
        public PluginRegistry(string pluginsFolder = null)
        {
            _pluginsFolder = pluginsFolder
                ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins");
            
            LoadBuiltInPlugins();

            LoadExternalPlugins();
        }
        public IPlugin GetByType(Type type)
        {
            _byType.TryGetValue(type, out var plugin);
            return plugin;
        }
        
        public IPlugin GetByTypeName(string typeName)
        {
            return _byName.Values
                .FirstOrDefault(p =>
                    p.FigureType.Name == typeName);
        }

        private void LoadBuiltInPlugins()
        {
            var pluginTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => !t.IsAbstract
                         && typeof(FigurePlugin).IsAssignableFrom(t));

            foreach (Type type in pluginTypes)
            {
                try
                {
                    var plugin = (FigurePlugin)Activator.CreateInstance(type);
                    RegisterPlugin(plugin);
                    LoadLog.Add($"[Built-in] Loaded: {plugin.Name} ({type.Name})");
                }
                catch (Exception ex)
                {
                    LoadLog.Add($"[Built-in] Failed to load {type.Name}: {ex.Message}");
                }
            }
        }

        private void LoadExternalPlugins()
        {
            if (!Directory.Exists(_pluginsFolder))
            {
                Directory.CreateDirectory(_pluginsFolder);
                LoadLog.Add($"[External] Created plugins folder: {_pluginsFolder}");
                return;
            }

            string[] dllFiles = Directory.GetFiles(_pluginsFolder, "*.dll");

            if (dllFiles.Length == 0)
            {
                LoadLog.Add($"[External] No plugins found in: {_pluginsFolder}");
                return;
            }

            foreach (string dllPath in dllFiles)
            {
                LoadPluginFromFile(dllPath);
            }
        }
        
        private void LoadPluginFromFile(string dllPath)
        {
            string fileName = Path.GetFileName(dllPath);

            try
            {
                if (!PluginSigner.Verify(dllPath, out string verifyMessage))
                {
                    LoadLog.Add($"[External] REJECTED {fileName}: {verifyMessage}");
                    return;
                }

                LoadLog.Add($"[External] Signature OK: {fileName}");
                
                Assembly assembly = Assembly.LoadFrom(dllPath);

                var pluginTypes = assembly.GetTypes()
                    .Where(t => !t.IsAbstract
                             && typeof(IPlugin).IsAssignableFrom(t));

                int count = 0;
                foreach (Type type in pluginTypes)
                {
                    try
                    {
                        var plugin = (IPlugin)Activator.CreateInstance(type);
                        
                        ValidatePlugin(plugin);

                        RegisterPlugin(plugin);
                        LoadLog.Add($"[External] Registered: {plugin.Name} from {fileName}");
                        count++;
                    }
                    catch (Exception ex)
                    {
                        LoadLog.Add($"[External] Failed type {type.Name}: {ex.Message}");
                    }
                }

                if (count == 0)
                    LoadLog.Add($"[External] No valid plugins found in {fileName}");
            }
            catch (BadImageFormatException)
            {
                LoadLog.Add($"[External] {fileName} is not a valid .NET assembly");
            }
            catch (Exception ex)
            {
                LoadLog.Add($"[External] Error loading {fileName}: {ex.Message}");
            }
        }
        
        private static void ValidatePlugin(IPlugin plugin)
        {
            if (string.IsNullOrWhiteSpace(plugin.Name))
                throw new InvalidOperationException("Plugin.Name is empty");

            if (plugin.FigureType == null)
                throw new InvalidOperationException("Plugin.FigureType is null");

            if (plugin.ParameterNames == null || plugin.ParameterNames.Length == 0)
                throw new InvalidOperationException("Plugin.ParameterNames is empty");
        }
        
        private void RegisterPlugin(IPlugin plugin)
        {
            _byName[plugin.Name]       = plugin;
            _byType[plugin.FigureType] = plugin;
        }

        public IEnumerable<string> GetAvailableNames() => _byName.Keys;
        
        public IPlugin GetByName(string name) => _byName[name];
        
        public void DrawFigure(Graphics g, Figure figure)
        {
            if (_byType.TryGetValue(figure.GetType(), out IPlugin plugin))
                plugin.Draw(g, figure);
            else
                LoadLog.Add($"[Draw] No plugin for type: {figure.GetType().Name}");
        }
        
        public int Count => _byName.Count;
    }
}