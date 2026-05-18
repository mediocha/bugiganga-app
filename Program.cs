using System;
using System.Windows.Forms;
using PdfSplitter.Forms;

namespace PdfSplitter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.Run(new MainForm());
        }
    }
}