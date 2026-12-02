using System;
using System.Windows.Forms;

namespace LibTrack
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Dashboard());
        }
    }
}