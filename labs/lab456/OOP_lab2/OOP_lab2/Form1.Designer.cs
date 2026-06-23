using System.Drawing;
using System.Windows.Forms;

namespace OOP_lab2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ---- MenuStrip ----
            menuStrip = new MenuStrip();

            var settingsItem    = new ToolStripMenuItem("Настройки");
            processingMenuItem  = new ToolStripMenuItem("Обработка файла");

            settingsItem.DropDownItems.Add(processingMenuItem);
            menuStrip.Items.Add(settingsItem);

            // ---- Buttons ----
            btnAdd = new Button
            {
                Text     = "Добавить фигуру",
                Location = new Point(10, 35),
                Size     = new Size(140, 35)
            };
            btnAdd.Click += BtnAdd_Click;

            btnClear = new Button
            {
                Text     = "Очистить",
                Location = new Point(160, 35),
                Size     = new Size(100, 35)
            };
            btnClear.Click += BtnClear_Click;

            btnSave = new Button
            {
                Text     = "Сохранить",
                Location = new Point(270, 35),
                Size     = new Size(100, 35)
            };
            btnSave.Click += BtnSave_Click;

            btnLoad = new Button
            {
                Text     = "Загрузить",
                Location = new Point(380, 35),
                Size     = new Size(100, 35)
            };
            btnLoad.Click += BtnLoad_Click;

            btnReloadPlugins = new Button
            {
                Text     = "Обновить плагины",
                Location = new Point(490, 35),
                Size     = new Size(140, 35)
            };
            btnReloadPlugins.Click += BtnReloadPlugins_Click;

            btnOpenFolder = new Button
            {
                Text     = "Папка плагинов",
                Location = new Point(640, 35),
                Size     = new Size(130, 35)
            };
            btnOpenFolder.Click += BtnOpenFolder_Click;

            // ---- Active plugin label ----
            lblActivePlugin = new Label
            {
                Text      = "Обработка: выключена",
                Location  = new Point(10, 78),
                AutoSize  = true,
                ForeColor = Color.DarkBlue
            };

            // ---- Draw panel ----
            drawPanel = new Panel
            {
                Location    = new Point(0, 100),
                Size        = new Size(1000, 320),
                Anchor      = AnchorStyles.Top | AnchorStyles.Bottom
                            | AnchorStyles.Left | AnchorStyles.Right,
                BackColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            drawPanel.Paint += DrawPanel_Paint;

            // ---- Log listbox ----
            listBoxLog = new ListBox
            {
                Location = new Point(0, 425),
                Size     = new Size(1000, 100),
                Anchor   = AnchorStyles.Bottom
                         | AnchorStyles.Left
                         | AnchorStyles.Right,
                Font     = new Font("Consolas", 8f)
            };

            // ---- Form settings ----
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize    = new Size(1000, 530);
            Text          = "Графический редактор + Плагины (Лаб 5)";
            StartPosition = FormStartPosition.CenterScreen;
            MainMenuStrip = menuStrip;

            Controls.Add(menuStrip);
            Controls.Add(btnAdd);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(btnLoad);
            Controls.Add(btnReloadPlugins);
            Controls.Add(btnOpenFolder);
            Controls.Add(lblActivePlugin);
            Controls.Add(drawPanel);
            Controls.Add(listBoxLog);
        }

        private MenuStrip          menuStrip          = null!;
        private ToolStripMenuItem  processingMenuItem = null!;
        private Button             btnAdd             = null!;
        private Button             btnClear           = null!;
        private Button             btnSave            = null!;
        private Button             btnLoad            = null!;
        private Button             btnReloadPlugins   = null!;
        private Button             btnOpenFolder      = null!;
        private Label              lblActivePlugin    = null!;
        private Panel              drawPanel          = null!;
        private ListBox            listBoxLog         = null!;
    }
}