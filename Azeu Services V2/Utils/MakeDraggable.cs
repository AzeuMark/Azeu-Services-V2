using AzeuComponents;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Azeu_Services_V2.Utils
{
    /// <summary>
    /// Static helper class that makes any Control (usually a top title bar panel) draggable,
    /// so the parent Form can be moved around the screen.
    /// 
    /// This is a clean, reusable version of the draggable logic you already have in Form1.
    /// </summary>
    public static class DraggableForm
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        /// <summary>
        /// Makes the supplied control (and all its non-interactive children) draggable.
        /// Call this once in your form's constructor after InitializeComponent().
        /// 
        /// Example: DraggableForm.MakeDraggable(topPanel);
        /// </summary>
        /// <param name="titleControl">Usually your topPanel / title bar. Pass null to do nothing.</param>
        public static void MakeDraggable(Control titleControl)
        {
            if (titleControl == null)
                return;

            // Attach dragging to this control
            titleControl.MouseDown += DragMouseDown;

            // Recursively attach to all children, but skip interactive controls
            // so buttons, textboxes, etc. still work normally
            foreach (Control child in titleControl.Controls)
            {
                // Add any custom controls you want to skip here (AzeuButton is already included)
                if (child is Button or CheckBox or ComboBox or TextBox or NumericUpDown or LinkLabel or AzeuButton)
                    continue;

                MakeDraggable(child);
            }
        }

        /// <summary>
        /// Internal event handler that performs the actual Windows drag operation.
        /// </summary>
        private static void DragMouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            // Find the parent Form of the clicked control
            if (sender is Control ctrl && ctrl.FindForm() is Form form)
            {
                ReleaseCapture();
                SendMessage(form.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}