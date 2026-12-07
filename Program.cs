using System;
using System.Windows.Forms;
using LibraryManagementApp;

namespace LibTrack
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Database.Initialize();

            Application.Run(new Dashboard());
        }
    }
}