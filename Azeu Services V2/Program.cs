using static System.Windows.Forms.DataFormats;
using System.Security.Principal;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Principal;

namespace Azeu_Services_V2
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            if (!IsRunningAsAdministrator())
            {
                MessageBox.Show(
                    "This application requires administrator privileges.\n\n" +
                    "Please right-click and select 'Run as administrator'.",
                    "Administrator Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return; // Close app
            }


            var loginForm = new AuthenticationForm(); // Login
            Application.Run(loginForm);
        }
        private static bool IsRunningAsAdministrator()
        {
            using var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

    }
}