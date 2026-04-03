using AzeuComponents;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Azeu_Services_V2
{
    public partial class Form1 : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        private int _cornerRadius = 10;
        private int _strokeWidth = 0;
        private Color _strokeColor = Color.Black;
        public Form1()
        {
            InitializeComponent();
            MakeDraggable(topPanel);
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;
            this.Padding = new Padding(_strokeWidth);

        }

        private void closeAppBtn(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void minimizeAppBtn(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void MakeDraggable(Control control)
        {
            control.MouseDown += DragMouseDown;
            foreach (Control child in control.Controls)
            {
                // Skip controls that need their own click behavior
                if (child is Button or CheckBox or ComboBox or TextBox or NumericUpDown or LinkLabel or AzeuButton)
                    continue;

                MakeDraggable(child);
            }
        }


        private void DragMouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(
                _strokeWidth / 2,
                _strokeWidth / 2,
                this.Width - _strokeWidth,
                this.Height - _strokeWidth
            );

            using var path = GetRoundedRectPath(rect, _cornerRadius);
            using var pen = new Pen(_strokeColor, _strokeWidth);

            this.Region = new Region(GetRoundedRectPath(
                new Rectangle(0, 0, this.Width, this.Height), _cornerRadius));

            e.Graphics.DrawPath(pen, path);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();
        }

        private static System.Drawing.Drawing2D.GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            int diameter = radius * 2;
            var path = new System.Drawing.Drawing2D.GraphicsPath();

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}
