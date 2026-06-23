using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OOP_lab3.Models;
using OOP_lab3.Serialization;
using OOP_lab3.UI;

namespace OOP_lab3
{
    /// <summary>
    /// Main application window.
    /// Acts as the Controller in the MVC pattern:
    ///   - Model: List&lt;LibraryItem&gt; _catalog
    ///   - View:  ListBox, detail panel, toolbar labels
    ///   - Controller: this form — handles all user events
    /// </summary>
    public class MainForm : Form
    {
        // ── Model ────────────────────────────────────────────────────────────
        private readonly List<LibraryItem> _catalog = new();
        private readonly XmlCatalogSerializer _serializer = new();
        private int _nextId = 1;

        // ── View controls ────────────────────────────────────────────────────
        private readonly ListBox  _listBox;
        private readonly Label    _detailLabel;
        private readonly Label    _statusLabel;
        private readonly Button   _btnAdd, _btnEdit, _btnDelete, _btnSave, _btnLoad, _btnClear;
        private readonly ComboBox _typeCombo;

        public MainForm()
        {
            // ── Window setup ──────────────────────────────────────────────
            Text            = "Library Catalog — XML Serialization";
            Size            = new Size(820, 580);
            MinimumSize     = new Size(700, 480);
            StartPosition   = FormStartPosition.CenterScreen;
            Font            = new Font("Segoe UI", 9.5f);
            BackColor       = Color.FromArgb(245, 247, 250);

            // ── Toolbar panel ─────────────────────────────────────────────
            var toolbar = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 54,
                BackColor = Color.FromArgb(40, 60, 100),
                Padding   = new Padding(8, 8, 8, 8)
            };

            _typeCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location      = new Point(10, 14),
                Size          = new Size(170, 28),
                Font          = new Font("Segoe UI", 9.5f)
            };
            foreach (var tag in ItemFactory.RegisteredTags)
                _typeCombo.Items.Add(tag);
            _typeCombo.SelectedIndex = 0;

            _btnAdd    = MakeBtn("＋ Add",    Color.FromArgb(46, 160, 67),  new Point(188, 12));
            _btnEdit   = MakeBtn("✎ Edit",    Color.FromArgb(14, 118, 168), new Point(290, 12));
            _btnDelete = MakeBtn("✕ Delete",  Color.FromArgb(180, 50,  50), new Point(392, 12));
            _btnSave   = MakeBtn("💾 Save XML",  Color.FromArgb(100, 80, 160), new Point(510, 12));
            _btnLoad   = MakeBtn("📂 Load XML",  Color.FromArgb(80, 130, 80),  new Point(628, 12));
            _btnClear  = MakeBtn("⊘ Clear",   Color.FromArgb(130, 100, 40), new Point(730, 12));

            toolbar.Controls.AddRange(new Control[]
                { _typeCombo, _btnAdd, _btnEdit, _btnDelete, _btnSave, _btnLoad, _btnClear });

            // ── List box (left) ───────────────────────────────────────────
            _listBox = new ListBox
            {
                Dock              = DockStyle.Left,
                Width             = 360,
                Font              = new Font("Consolas", 9.5f),
                BackColor         = Color.White,
                BorderStyle       = BorderStyle.None,
                IntegralHeight    = false,
                ItemHeight        = 22
            };
            _listBox.SelectedIndexChanged += ListBox_SelectionChanged;
            _listBox.DoubleClick          += (s, e) => EditSelected();

            // ── Detail panel (right) ──────────────────────────────────────
            var detailPanel = new Panel
            {
                Dock      = DockStyle.Fill,
                Padding   = new Padding(14),
                BackColor = Color.White
            };
            _detailLabel = new Label
            {
                Dock      = DockStyle.Fill,
                Font      = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(40, 40, 40),
                TextAlign = ContentAlignment.TopLeft
            };
            detailPanel.Controls.Add(_detailLabel);

            // Splitter between listbox and detail panel
            var splitter = new Splitter { Dock = DockStyle.Left, Width = 6 };

            // ── Status bar ────────────────────────────────────────────────
            _statusLabel = new Label
            {
                Dock      = DockStyle.Bottom,
                Height    = 24,
                BackColor = Color.FromArgb(220, 225, 235),
                ForeColor = Color.FromArgb(50, 50, 80),
                Font      = new Font("Segoe UI", 8.5f),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(8, 0, 0, 0),
                Text      = "Ready."
            };

            // ── Wire button events ─────────────────────────────────────────
            _btnAdd.Click    += BtnAdd_Click;
            _btnEdit.Click   += (s, e) => EditSelected();
            _btnDelete.Click += BtnDelete_Click;
            _btnSave.Click   += BtnSave_Click;
            _btnLoad.Click   += BtnLoad_Click;
            _btnClear.Click  += BtnClear_Click;

            // ── Layout ────────────────────────────────────────────────────
            Controls.Add(detailPanel);
            Controls.Add(splitter);
            Controls.Add(_listBox);
            Controls.Add(toolbar);
            Controls.Add(_statusLabel);
        }

        // ── Helper: create styled toolbar button ─────────────────────────────
        private static Button MakeBtn(string text, Color back, Point loc) =>
            new Button
            {
                Text      = text,
                Location  = loc,
                Size      = new Size(96, 30),
                BackColor = back,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };

        // ── Refresh list box from _catalog ──────────────────────────────────
        private void RefreshList()
        {
            _listBox.Items.Clear();
            foreach (var item in _catalog)
                _listBox.Items.Add(item);   // uses item.ToString()

            UpdateStatus();
        }

        // ── Show property details for the selected item ──────────────────────
        private void ListBox_SelectionChanged(object sender, EventArgs e)
        {
            if (_listBox.SelectedItem is not LibraryItem item)
            {
                _detailLabel.Text = "";
                return;
            }

            // Build detail text using the EditFields descriptor list
            var lines = new System.Text.StringBuilder();
            lines.AppendLine($"Type: {item.TypeLabel}");
            lines.AppendLine(new string('─', 36));

            if (EditItemDialog.EditFields.TryGetValue(item.GetType(), out var fields))
            {
                foreach (var fd in fields)
                    lines.AppendLine($"{fd.Label,-18}: {fd.Getter(item)}");
            }

            _detailLabel.Text = lines.ToString();
        }

        // ── Add button: create a blank item of the selected type ─────────────
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string tag = _typeCombo.SelectedItem?.ToString() ?? "";
            LibraryItem? item = ItemFactory.Create(tag);
            if (item == null) return;

            item.Id    = _nextId++;
            item.Title = "New " + tag;
            item.Year  = DateTime.Now.Year;

            // Let the user fill in all fields immediately
            using var dlg = new EditItemDialog(item);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _catalog.Add(item);
            RefreshList();
            _listBox.SelectedItem = item;
            SetStatus($"Added: {item}");
        }

        // ── Edit: open EditItemDialog for the currently selected item ─────────
        private void EditSelected()
        {
            if (_listBox.SelectedItem is not LibraryItem item) return;

            using var dlg = new EditItemDialog(item);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            // Update the list box text (ToString may have changed)
            int idx = _listBox.SelectedIndex;
            RefreshList();
            _listBox.SelectedIndex = idx;
            SetStatus($"Edited: {item}");
        }

        // ── Delete button ─────────────────────────────────────────────────────
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_listBox.SelectedItem is not LibraryItem item) return;
            if (MessageBox.Show($"Delete «{item.Title}»?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            _catalog.Remove(item);
            RefreshList();
            _detailLabel.Text = "";
            SetStatus($"Deleted: {item.Title}");
        }

        // ── Save XML ──────────────────────────────────────────────────────────
        private void BtnSave_Click(object sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Filter      = "XML files|*.xml",
                FileName    = "catalog.xml",
                Title       = "Save catalog"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _serializer.Save(_catalog, dlg.FileName);
                SetStatus($"Saved {_catalog.Count} items → {Path.GetFileName(dlg.FileName)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Load XML ──────────────────────────────────────────────────────────
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "XML files|*.xml",
                Title  = "Load catalog"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var loaded = _serializer.Load(dlg.FileName);
                _catalog.Clear();
                _catalog.AddRange(loaded);

                // Reset ID counter above the max loaded ID
                _nextId = 1;
                foreach (var item in _catalog)
                    if (item.Id >= _nextId) _nextId = item.Id + 1;

                RefreshList();
                SetStatus($"Loaded {_catalog.Count} items ← {Path.GetFileName(dlg.FileName)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Clear all ─────────────────────────────────────────────────────────
        private void BtnClear_Click(object sender, EventArgs e)
        {
            if (_catalog.Count == 0) return;
            if (MessageBox.Show("Clear all items?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            _catalog.Clear();
            _nextId = 1;
            RefreshList();
            _detailLabel.Text = "";
            SetStatus("Catalog cleared.");
        }

        private void UpdateStatus() =>
            SetStatus($"{_catalog.Count} item(s) in catalog.");

        private void SetStatus(string msg) =>
            _statusLabel.Text = "  " + msg;
    }
}
