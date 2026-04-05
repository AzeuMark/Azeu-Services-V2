using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Azeu_Services_V2.UserControlForms
{
    public partial class Settings : UserControl
    {
        public Settings()
        {
            InitializeComponent();
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            
        }
    }

    public class HidePanelScrollbar
    {
        private const int WS_HSCROLL = 0x00100000;
        private const int WS_VSCROLL = 0x00200000;
        private const int GWL_STYLE = -16;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        public static void MakeScrollableWithoutScrollbars(Panel panel)
        {
            panel.AutoScroll = true; // Enable scrolling
            panel.HandleCreated += (s, e) =>
            {
                int style = GetWindowLong(panel.Handle, GWL_STYLE);
                style &= ~WS_HSCROLL; // Remove horizontal scrollbar
                style &= ~WS_VSCROLL; // Remove vertical scrollbar
                SetWindowLong(panel.Handle, GWL_STYLE, style);
            };
        }
    }
}
