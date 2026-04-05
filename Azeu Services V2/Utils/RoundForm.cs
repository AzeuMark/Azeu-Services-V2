using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Azeu_Services_V2.Utils
{
    /// <summary>
    /// Static helper class to apply rounded corners + custom border stroke to any WinForms Form.
    /// Works with .NET 8 WinForms.
    /// </summary>
    public static class RoundForm
    {
        // ==================== EDIT THESE DEFAULTS HERE (FAST & EASY) ====================
        // Change these values once at the top of the class and ALL future calls will use them.
        // You can still override any value when you call ApplyRoundedness() on a specific form.

        /// <summary>
        /// Default rounded corner radius (in pixels). Change this number to adjust globally.
        /// </summary>
        public static int DefaultCornerRadius = 8;

        /// <summary>
        /// Default border stroke thickness (in pixels). Change this number to adjust globally.
        /// </summary>
        public static int DefaultBorderThickness = 1;

        /// <summary>
        /// Default border stroke color. Change this to adjust globally.
        /// </summary>
        public static Color DefaultBorderColor = Color.Gray;
        // ================================================================================

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();

            if (radius <= 0 || bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int r = Math.Min(radius, Math.Min(bounds.Width / 2, bounds.Height / 2));
            int diameter = r * 2;

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);

            path.CloseFigure();
            return path;
        }

        private static void SetRoundedRegion(Form form, int radius)
        {
            if (form == null || form.Width <= 1 || form.Height <= 1) return;

            using var path = CreateRoundedPath(new Rectangle(0, 0, form.Width, form.Height), radius);
            form.Region = new Region(path);
        }

        /// <summary>
        /// Applies rounded corners and border stroke to the form.
        /// Call this once in your form's constructor (after InitializeComponent()).
        /// </summary>
        /// <param name="form">The form to style</param>
        /// <param name="cornerRadius">
        /// Roundedness radius (leave blank or pass -1 to use the DefaultCornerRadius at the top)
        /// </param>
        /// <param name="borderThickness">
        /// Border stroke thickness (leave blank or pass -1 to use the DefaultBorderThickness at the top)
        /// </param>
        /// <param name="borderColor">
        /// Border stroke color (leave blank to use the DefaultBorderColor at the top)
        /// </param>
        public static void ApplyRoundedness(Form form,
            int cornerRadius = -1,
            int borderThickness = -1,
            Color borderColor = default)
        {
            if (form == null)
                throw new ArgumentNullException(nameof(form));

            // Use global defaults from the top of the class if no value was passed
            if (cornerRadius < 0) cornerRadius = DefaultCornerRadius;
            if (borderThickness < 0) borderThickness = DefaultBorderThickness;
            if (borderColor.IsEmpty) borderColor = DefaultBorderColor;

            // Clamp values to safe ranges
            if (cornerRadius < 0) cornerRadius = 0;
            if (borderThickness < 0) borderThickness = 0;

            form.FormBorderStyle = FormBorderStyle.None;

            // Initial rounded region
            SetRoundedRegion(form, cornerRadius);

            // Update region on every resize
            form.Resize += (sender, e) =>
            {
                if (sender is Form f)
                    SetRoundedRegion(f, cornerRadius);
            };

            // Draw the custom border
            form.Paint += (sender, e) =>
            {
                if (sender is not Form f || e.Graphics == null) return;

                int offset = borderThickness / 2;
                var drawRect = new Rectangle(
                    offset,
                    offset,
                    f.ClientSize.Width - borderThickness,
                    f.ClientSize.Height - borderThickness);

                int adjustedRadius = Math.Max(0, cornerRadius - offset);

                using var path = CreateRoundedPath(drawRect, adjustedRadius);
                using var pen = new Pen(borderColor, borderThickness);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawPath(pen, path);
            };

            // Make form draggable by clicking anywhere
            form.MouseDown += (sender, e) =>
            {
                if (e.Button == MouseButtons.Left && sender is Form f)
                {
                    ReleaseCapture();
                    SendMessage(f.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                }
            };

            form.Invalidate();
        }
    }
}