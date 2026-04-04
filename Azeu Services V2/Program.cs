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
            ApplicationConfiguration.Initialize();

            if (!IsRunningAsAdministrator())
            {
                if (GlobalData.IsDeployed)
                {
                    MessageBox.Show(
                    "This application requires administrator privileges.\n\n" +
                    "The app will now restart as administrator.",
                    "Administrator Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                }

                RestartAsAdministrator();
                return;
            }

            if (!GlobalData.IsDeployed)
            {
                //MessageBox.Show(
                //    "Running in development mode. Authentication is bypassed.",
                //    "Development Mode",
                //    MessageBoxButtons.OK,
                //    MessageBoxIcon.Information
                //);
                Application.Run(new Form1());
            }
            else
            {
                Application.Run(new AuthenticationForm());
            }

            
        }

        private static bool IsRunningAsAdministrator()
        {
            using var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        private static void RestartAsAdministrator()
        {
            try
            {
                var processPath = Environment.ProcessPath;
                if (string.IsNullOrWhiteSpace(processPath))
                {
                    return;
                }

                var startInfo = new ProcessStartInfo
                {
                    FileName = processPath,
                    UseShellExecute = true,
                    Verb = "runas"
                };

                Process.Start(startInfo);
            }
            catch (Win32Exception)
            {
                MessageBox.Show(
                    "Administrator privileges are required to continue.",
                    "Elevation Cancelled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

    }
}