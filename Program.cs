using System;
using System.Windows.Forms;
using Deej.Services;

namespace Deej
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            var app = new DeejApplication();
            Application.Run(app);
        }
    }
}