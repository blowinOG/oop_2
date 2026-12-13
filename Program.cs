using System;
using System.Windows.Forms;

namespace Lab2
{
    internal static class Program
    {
        // Точка входа в Windows Forms-приложение.
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
