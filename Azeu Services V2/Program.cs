using static System.Windows.Forms.DataFormats;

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
            var loginForm = new Form1(); // Login
            Application.Run(loginForm);
        }
    }
}