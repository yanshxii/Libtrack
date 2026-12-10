
namespace LibraryManagementApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Initialize database
            Database.Initialize();

            // Open Transaction Management
            Application.Run(new AttendanceForm());
        }
    }
}
