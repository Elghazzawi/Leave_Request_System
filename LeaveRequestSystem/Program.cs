using System;
using System.Windows.Forms;

namespace LeaveRequestSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                DatabaseHelper.InitializeDatabase();
            }
            catch
            {
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}