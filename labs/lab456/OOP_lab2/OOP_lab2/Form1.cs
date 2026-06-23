using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FriendEncryptionPlugin;
using OOP_lab2.Patterns.Adapter;
using OOP_lab2.Patterns.Decorator;
using OOP_lab2.Patterns.Observer;
using OOP_lab2.Plugins;

namespace OOP_lab2
{

    public partial class Form1 : Form, IPluginObserver
    {
        private PluginRegistry      _registry;
        private ProcessingRegistry  _processingRegistry;
        private FigureSerializer    _serializer;
        private List<Figure>        _figures = new();
        private IProcessingPlugin?  _activeProcessingPlugin;
        
        private readonly List<string> _processingLog = new();

        public Form1()
        {
            InitializeComponent();
            
            PluginEventManager.Instance.Subscribe(this);
            
            _registry = new PluginRegistry();
            
            _processingRegistry = new ProcessingRegistry();
            
            _serializer = new FigureSerializer(_registry);
            
            FillProcessingMenu();
            
            ShowLog();
            
            if (_processingRegistry.Plugins.Count > 0)
            {
                _activeProcessingPlugin =
                    _processingRegistry.Plugins.First();
                UpdatePluginLabel();
            }
        }
        
        private void FillProcessingMenu()
        {
            processingMenuItem.DropDownItems.Clear();
            
            var noneItem = new ToolStripMenuItem("Без обработки");
            noneItem.Click += (s, e) =>
            {
                _activeProcessingPlugin = null;
                UpdatePluginLabel();
                PluginEventManager.Instance
                    .NotifyPluginSelected("None");
            };
            processingMenuItem.DropDownItems.Add(noneItem);
            
            foreach (var plugin in _processingRegistry.Plugins)
            {
                AddPluginToMenu(plugin);
            }
            
            AddFriendEncryptionPlugin();
        }
        private void AddPluginToMenu(IProcessingPlugin plugin)
        {
            var logged = new LoggingProcessingPlugin(
                plugin, _processingLog);

            var item     = new ToolStripMenuItem(plugin.Name);
            var captured = (IProcessingPlugin)logged;

            item.Click += (s, e) =>
            {
                _activeProcessingPlugin = captured;
                UpdatePluginLabel();
                PluginEventManager.Instance
                    .NotifyPluginSelected(plugin.Name);
            };

            processingMenuItem.DropDownItems.Add(item);
        }
        
        private void AddFriendEncryptionPlugin()
        {
            IFriendEncryptionPlugin friendPlugin =
                new XorEncryptionPlugin();
            
            IProcessingPlugin adapted =
                new EncryptionPluginAdapter(
                    friendPlugin,
                    key: "MySecretKey123");
            
            IProcessingPlugin logged =
                new LoggingProcessingPlugin(
                    adapted, _processingLog);
            
            var item = new ToolStripMenuItem(adapted.Name);
            item.Click += (s, e) =>
            {
                _activeProcessingPlugin = logged;
                UpdatePluginLabel();
                PluginEventManager.Instance
                    .NotifyPluginSelected(adapted.Name);
            };

            processingMenuItem.DropDownItems.Add(item);

            listBoxLog.Items.Add(
                "[Adapter] Friend's encryption plugin added: " +
                adapted.Name);
        }
        
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var dlg = new AddFigureDialog(_registry);

            if (dlg.ShowDialog(this) == DialogResult.OK &&
                dlg.Result != null)
            {
                _figures.Add(dlg.Result);
                drawPanel.Invalidate();
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            _figures.Clear();
            drawPanel.Invalidate();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (_figures.Count == 0)
            {
                MessageBox.Show("Нет фигур для сохранения!");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Сохранить фигуры"
            };
            
            if (_activeProcessingPlugin != null)
            {
                bool isEncryption = _activeProcessingPlugin
                    .Name.Contains("Encryption") ||
                    _activeProcessingPlugin.Name.Contains("XOR");

                if (isEncryption)
                {
                    dialog.Filter     = "Encrypted files (*.xml.enc)|*.xml.enc";
                    dialog.DefaultExt = "enc";
                    dialog.FileName   = "figures.xml";
                }
                else
                {
                    dialog.Filter     = "JSON файлы (*.json)|*.json";
                    dialog.DefaultExt = "json";
                    dialog.FileName   = "figures.json";
                }
            }
            else
            {
                dialog.Filter     = "XML файлы (*.xml)|*.xml";
                dialog.DefaultExt = "xml";
                dialog.FileName   = "figures.xml";
            }

            if (dialog.ShowDialog() != DialogResult.OK) return;

            string savedPath = dialog.FileName;

            try
            {
                if (_activeProcessingPlugin != null)
                {
                    string tempXml = Path.ChangeExtension(
                        savedPath.Replace(".enc", ""), ".xml");

                    _serializer.SaveToXml(_figures, tempXml);
                    listBoxLog.Items.Add(
                        $"[Save] Temp XML: {tempXml}");
                    
                    PluginEventManager.Instance
                        .NotifyProcessingStarted("Save", tempXml);
                    
                    string result = _activeProcessingPlugin
                        .ProcessBeforeSave(tempXml);
                    
                    PluginEventManager.Instance
                        .NotifyProcessingFinished("Save", result);
                    
                    if (File.Exists(tempXml) && tempXml != result)
                        File.Delete(tempXml);
                    
                    foreach (var msg in _processingLog)
                        listBoxLog.Items.Add(msg);
                    _processingLog.Clear();

                    MessageBox.Show(
                        $"Сохранено:\n{result}",
                        "Успех",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    _serializer.SaveToXml(_figures, savedPath);

                    MessageBox.Show(
                        $"Сохранено:\n{savedPath}",
                        "Успех");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void BtnLoad_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Загрузить фигуры"
            };
            
            if (_activeProcessingPlugin != null)
            {
                bool isEncryption = _activeProcessingPlugin
                    .Name.Contains("Encryption") ||
                    _activeProcessingPlugin.Name.Contains("XOR");

                dialog.Filter = isEncryption
                    ? "Encrypted files (*.enc)|*.enc|All (*.*)|*.*"
                    : "JSON файлы (*.json)|*.json|All (*.*)|*.*";
            }
            else
            {
                dialog.Filter = "XML файлы (*.xml)|*.xml|" +
                                "All (*.*)|*.*";
            }

            if (dialog.ShowDialog() != DialogResult.OK) return;

            string path = dialog.FileName;

            try
            {
                string xmlPath = path;

                if (_activeProcessingPlugin != null)
                {
                    PluginEventManager.Instance
                        .NotifyProcessingStarted("Load", path);
                    
                    xmlPath = _activeProcessingPlugin
                        .ProcessAfterLoad(path);
                    
                    PluginEventManager.Instance
                        .NotifyProcessingFinished("Load", xmlPath);
                    
                    foreach (var msg in _processingLog)
                        listBoxLog.Items.Add(msg);
                    _processingLog.Clear();
                }
                
                _figures = _serializer.LoadFromXml(xmlPath);
                
                if (_activeProcessingPlugin != null &&
                    xmlPath != path &&
                    File.Exists(xmlPath))
                {
                    File.Delete(xmlPath);
                }

                drawPanel.Invalidate();

                MessageBox.Show(
                    $"Загружено фигур: {_figures.Count}",
                    "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка: {ex.Message}", "Ошибка");
            }
        }
        
        private void BtnReloadPlugins_Click(
            object? sender, EventArgs e)
        {
            _registry           = new PluginRegistry();
            _processingRegistry = new ProcessingRegistry();
            _serializer         = new FigureSerializer(_registry);

            FillProcessingMenu();
            ShowLog();

            MessageBox.Show(
                $"Плагины перезагружены.\n" +
                $"Фигур: {_registry.Count}\n" +
                $"Обработок: {_processingRegistry.Plugins.Count}",
                "Плагины");
        }
        
        private void BtnOpenFolder_Click(
            object? sender, EventArgs e)
        {
            string folder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "plugins");

            Directory.CreateDirectory(folder);
            System.Diagnostics.Process.Start(
                "explorer.exe", folder);
        }
        
        private void DrawPanel_Paint(
            object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            foreach (var figure in _figures)
                _registry.DrawFigure(e.Graphics, figure);
        }


        public void OnPluginLoaded(string pluginName)
        {
            listBoxLog.Items.Add(
                $"[Event] Plugin loaded: {pluginName}");
        }
        
        public void OnPluginSelected(string pluginName)
        {
            listBoxLog.Items.Add(
                $"[Event] Plugin selected: {pluginName}");
        }
        
        public void OnProcessingStarted(
            string operation, string path)
        {
            listBoxLog.Items.Add(
                $"[Event] {operation} started: {path}");
        }
        
        public void OnProcessingFinished(
            string operation, string result)
        {
            listBoxLog.Items.Add(
                $"[Event] {operation} done: {result}");
        }
        

        private void UpdatePluginLabel()
        {
            lblActivePlugin.Text = _activeProcessingPlugin != null
                ? $"Обработка: {_activeProcessingPlugin.Name}"
                : "Обработка: выключена";
        }

        private void ShowLog()
        {
            listBoxLog.Items.Clear();

            listBoxLog.Items.Add(
                $"=== Figure plugins: {_registry.Count} ===");

            foreach (var msg in _registry.LoadLog)
                listBoxLog.Items.Add(msg);

            listBoxLog.Items.Add(
                $"=== Processing plugins: " +
                $"{_processingRegistry.Plugins.Count} ===");

            foreach (var msg in _processingRegistry.LoadLog)
                listBoxLog.Items.Add(msg);
        }
    }
}