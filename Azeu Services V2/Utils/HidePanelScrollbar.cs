using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Azeu_Services_V2.Utils
{
    public static class HidePanelScrollbar
    {
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        private const int GWL_STYLE = -16;
        private const int WS_HSCROLL = 0x00100000;
        private const int WS_VSCROLL = 0x00200000;

        /// <summary>
        /// Hides the scrollbars of the given Panel while keeping it scrollable.
        /// </summary>
        /// <param name="panel">The panel to hide scrollbars from.</param>
        public static void Apply(Panel panel)
        {
            if (panel == null) return;

            panel.AutoScroll = true; // still scrollable

            int style = GetWindowLong(panel.Handle, GWL_STYLE);
            style &= ~WS_HSCROLL;
            style &= ~WS_VSCROLL;
            SetWindowLong(panel.Handle, GWL_STYLE, style);
        }
    }
}