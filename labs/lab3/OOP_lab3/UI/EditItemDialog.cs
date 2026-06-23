using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OOP_lab3.Models;

namespace OOP_lab3.UI
{
    /// <summary>
    /// A dialog window that allows the user to edit properties of a LibraryItem.
    /// Uses a property bag (list of (label, getter, setter)) populated by each
    /// concrete item subclass via the static EditFields registry.
    /// No if-else or switch is used to decide which fields to show — each type
    /// registers its own field descriptors.
    /// </summary>
    public class EditItemDialog : Form
    {
        /// <summary>
        /// Describes a single editable field: its display label and
        /// how to get/set the string representation of the property.
        /// </summary>
        public record FieldDescriptor(
            string Label,
            Func<LibraryItem, string> Getter,
            Action<LibraryItem, string> Setter);

        /// <summary>
        /// Registry mapping each concrete type to its list of editable fields.
        /// A new type only needs to add an entry here — no existing code changes.
        /// </summary>
        public static readonly Dictionary<Type, List<FieldDescriptor>> EditFields =
            new Dictionary<Type, List<FieldDescriptor>>
            {
                [typeof(Book)] = new List<FieldDescriptor>
                {
                    new("Title",     i => i.Title, (i, v) => i.Title = v),
                    new("Year",      i => i.Year.ToString(), (i, v) => i.Year = int.Parse(v)),
                    new("Author",    i => ((Book)i).Author,    (i, v) => ((Book)i).Author = v),
                    new("Publisher", i => ((Book)i).Publisher, (i, v) => ((Book)i).Publisher = v),
                    new("PageCount", i => ((Book)i).PageCount.ToString(), (i, v) => ((Book)i).PageCount = int.Parse(v)),
                },
                [typeof(Magazine)] = new List<FieldDescriptor>
                {
                    new("Title",       i => i.Title, (i, v) => i.Title = v),
                    new("Year",        i => i.Year.ToString(), (i, v) => i.Year = int.Parse(v)),
                    new("IssueNumber", i => ((Magazine)i).IssueNumber.ToString(), (i, v) => ((Magazine)i).IssueNumber = int.Parse(v)),
                    new("Topic",       i => ((Magazine)i).Topic, (i, v) => ((Magazine)i).Topic = v),
                },
                [typeof(Newspaper)] = new List<FieldDescriptor>
                {
                    new("Title",           i => i.Title, (i, v) => i.Title = v),
                    new("Year",            i => i.Year.ToString(), (i, v) => i.Year = int.Parse(v)),
                    new("PublicationDate", i => ((Newspaper)i).PublicationDate, (i, v) => ((Newspaper)i).PublicationDate = v),
                    new("Circulation",     i => ((Newspaper)i).Circulation.ToString(), (i, v) => ((Newspaper)i).Circulation = int.Parse(v)),
                },
                [typeof(Textbook)] = new List<FieldDescriptor>
                {
                    new("Title",          i => i.Title, (i, v) => i.Title = v),
                    new("Year",           i => i.Year.ToString(), (i, v) => i.Year = int.Parse(v)),
                    new("Author",         i => ((Book)i).Author,    (i, v) => ((Book)i).Author = v),
                    new("Publisher",      i => ((Book)i).Publisher, (i, v) => ((Book)i).Publisher = v),
                    new("PageCount",      i => ((Book)i).PageCount.ToString(), (i, v) => ((Book)i).PageCount = int.Parse(v)),
                    new("Subject",        i => ((Textbook)i).Subject,        (i, v) => ((Textbook)i).Subject = v),
                    new("EducationLevel", i => ((Textbook)i).EducationLevel, (i, v) => ((Textbook)i).EducationLevel = v),
                },
                [typeof(ScientificJournal)] = new List<FieldDescriptor>
                {
                    new("Title",         i => i.Title, (i, v) => i.Title = v),
                    new("Year",          i => i.Year.ToString(), (i, v) => i.Year = int.Parse(v)),
                    new("IssueNumber",   i => ((Magazine)i).IssueNumber.ToString(), (i, v) => ((Magazine)i).IssueNumber = int.Parse(v)),
                    new("Topic",         i => ((Magazine)i).Topic, (i, v) => ((Magazine)i).Topic = v),
                    new("ImpactFactor",  i => ((ScientificJournal)i).ImpactFactor.ToString(), (i, v) => ((ScientificJournal)i).ImpactFactor = double.Parse(v)),
                    new("ResearchField", i => ((ScientificJournal)i).ResearchField, (i, v) => ((ScientificJournal)i).ResearchField = v),
                },
                [typeof(Encyclopedia)] = new List<FieldDescriptor>
                {
                    new("Title",     i => i.Title, (i, v) => i.Title = v),
                    new("Year",      i => i.Year.ToString(), (i, v) => i.Year = int.Parse(v)),
                    new("Author",    i => ((Book)i).Author,    (i, v) => ((Book)i).Author = v),
                    new("Publisher", i => ((Book)i).Publisher, (i, v) => ((Book)i).Publisher = v),
                    new("PageCount", i => ((Book)i).PageCount.ToString(), (i, v) => ((Book)i).PageCount = int.Parse(v)),
                    new("Volume",    i => ((Encyclopedia)i).Volume.ToString(), (i, v) => ((Encyclopedia)i).Volume = int.Parse(v)),
                    new("Edition",   i => ((Encyclopedia)i).Edition, (i, v) => ((Encyclopedia)i).Edition = v),
                },
            };

        private readonly LibraryItem _item;
        private readonly List<TextBox> _inputs = new();
        private readonly List<FieldDescriptor> _fields;

        /// <summary>
        /// Constructs the dialog for the given item.
        /// Dynamically generates one label+textbox row per registered field.
        /// </summary>
        public EditItemDialog(LibraryItem item)
        {
            _item = item;
            _fields = EditFields.TryGetValue(item.GetType(), out var f) ? f : new List<FieldDescriptor>();

            Text = $"Edit — {item.TypeLabel}";
            Size = new Size(420, 80 + _fields.Count * 38 + 60);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            // Build one row per field descriptor
            for (int i = 0; i < _fields.Count; i++)
            {
                var fd = _fields[i];
                int y = 12 + i * 36;

                Controls.Add(new Label
                {
                    Text = fd.Label + ":",
                    Location = new Point(12, y + 4),
                    Size = new Size(120, 22),
                    TextAlign = ContentAlignment.MiddleRight
                });

                var tb = new TextBox
                {
                    Text = fd.Getter(item),
                    Location = new Point(140, y),
                    Size = new Size(240, 26)
                };
                Controls.Add(tb);
                _inputs.Add(tb);
            }

            int btnY = 20 + _fields.Count * 36;

            var btnOk = new Button { Text = "Save", Location = new Point(200, btnY), Size = new Size(80, 30) };
            btnOk.Click += BtnOk_Click;
            Controls.Add(btnOk);
            AcceptButton = btnOk;

            var btnCancel = new Button { Text = "Cancel", Location = new Point(290, btnY), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };
            Controls.Add(btnCancel);
            CancelButton = btnCancel;
        }

        /// <summary>
        /// Applies all text-box values back to the item via the registered setters.
        /// Shows an error message if parsing fails.
        /// </summary>
        private void BtnOk_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < _fields.Count; i++)
                    _fields[i].Setter(_item, _inputs[i].Text.Trim());

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid value: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
