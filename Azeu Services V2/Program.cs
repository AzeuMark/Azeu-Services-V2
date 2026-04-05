using System;
using System.Threading;
using System.Windows.Forms;

namespace Azeu_Services_V2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            const string mutexName = "Azeu_Services_V2_SingleInstance";

            using Mutex mutex = new Mutex(true, mutexName, out bool isNewInstance);

            if (!isNewInstance)
            {
                DialogResult result = MessageBox.Show(
                    "The application is already running. Do you want to show it?",
                    "Application Running",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // Find and bring the hidden window to front
                    var hwnd = NativeMethods.FindWindow(null, "AuthenticationForm"); // Change to your Form's Text/Title
                    if (hwnd != IntPtr.Zero)
                    {
                        NativeMethods.ShowWindow(hwnd, 9); // SW_RESTORE = 9
                        NativeMethods.SetForegroundWindow(hwnd);
                    }
                }

                return; // Exit the second instance
            }

            ApplicationConfiguration.Initialize();

            if (GlobalData.IsDeployed)
            {
                Application.Run(new AuthenticationForm());
            } else {
                Application.Run(new Form1());
            }
        }
    }

    internal static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        internal static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        internal static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        internal static extern bool SetForegroundWindow(IntPtr hWnd);
    }
}