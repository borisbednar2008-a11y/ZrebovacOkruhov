using System;
using System.Windows.Forms;

namespace ZrebovacOkruhov
{
    internal static class Program
    {
        // Tu sa program začína. Zapne moderný vzhľad a otvorí hlavné okno.
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
