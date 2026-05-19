using System;
using System.Windows.Forms;
using Apresentacao;

namespace Apresentacao
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            
            Application.Run(new DisciplinaForm());
        }
    }
}