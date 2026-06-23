using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OOP_lab2
{
    public class AddFigureDialog : Form
    {
        private readonly ComboBox _typeCombo;
        private readonly Panel _paramsPanel;
        private readonly List<TextBox> _paramInputs = new List<TextBox>();
        private readonly PluginRegistry _registry;

        public Figure Result { get; private set; }

        public AddFigureDialog(PluginRegistry registry)
        {
            _registry = registry;

            Text = "Добавить фигуру";
            Size = new Size(400, 450);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            
            Controls.Add(new Label
            {
                Text = "Тип фигуры:",
                Location = new Point(15, 15),
                AutoSize = true
            });

            _typeCombo = new ComboBox
            {
                Location = new Point(15, 38),
                Size = new Size(350, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var name in registry.GetAvailableNames())
                _typeCombo.Items.Add(name);
            _typeCombo.SelectedIndexChanged += TypeChanged;
            Controls.Add(_typeCombo);
            
            Controls.Add(new Label
            {
                Text = "Параметры:",
                Location = new Point(15, 72),
                AutoSize = true
            });

            _paramsPanel = new Panel
            {
                Location = new Point(15, 95),
                Size = new Size(350, 250),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(_paramsPanel);
            
            var btnOk = new Button
            {
                Text = "Создать",
                Location = new Point(195, 365),
                Size = new Size(80, 30)
            };
            btnOk.Click += BtnOk_Click;
            Controls.Add(btnOk);

            var btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(285, 365),
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel
            };
            Controls.Add(btnCancel);

            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }
        
        private void TypeChanged(object sender, EventArgs e)
        {
            _paramsPanel.Controls.Clear();
            _paramInputs.Clear();

            if (_typeCombo.SelectedItem == null) return;

            var plugin = _registry.GetByName(_typeCombo.SelectedItem.ToString());

            for (int i = 0; i < plugin.ParameterNames.Length; i++)
            {
                _paramsPanel.Controls.Add(new Label
                {
                    Text = plugin.ParameterNames[i] + ":",
                    Location = new Point(5, i * 35 + 8),
                    AutoSize = true
                });

                var textBox = new TextBox
                {
                    Location = new Point(170, i * 35 + 5),
                    Size = new Size(150, 25),
                    Text = "100"
                };
                _paramsPanel.Controls.Add(textBox);
                _paramInputs.Add(textBox);
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (_typeCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип фигуры!");
                return;
            }

            try
            {
                var plugin = _registry.GetByName(_typeCombo.SelectedItem.ToString());
                int[] values = _paramInputs.Select(tb => int.Parse(tb.Text)).ToArray();
                Result = plugin. Create(values);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Все параметры должны быть целыми числами!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}