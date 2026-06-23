using System;
using System.Windows.Forms;

namespace OOP_lab3
{
    /// <summary>
    /// Application entry point.
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
