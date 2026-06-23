using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace OOP_lab2;

public partial class Form1 : Form
{
    private readonly PluginRegistry _registry;
    private readonly List<Figure> _figures = new();

    public Form1()
    {
        InitializeComponent();
        
        _registry = new PluginRegistry();
    }

    private void BtnAdd_Click(object sender, EventArgs e)
    {
        using var dlg = new AddFigureDialog(_registry);
        if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Result != null)
        {
            _figures.Add(dlg.Result);
            drawPanel.Invalidate();
        }
    }

    private void BtnClear_Click(object sender, EventArgs e)
    {
        _figures.Clear();
        drawPanel.Invalidate();
    }

    private void DrawPanel_Paint(object sender, PaintEventArgs e)
    {
        foreach (var figure in _figures)
        {
            _registry.DrawFigure(e.Graphics, figure);
        }
    }
}