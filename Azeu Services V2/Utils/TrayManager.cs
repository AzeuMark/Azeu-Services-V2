using System;
using System.Drawing;
using System.Windows.Forms;

namespace Azeu_Services_V2.Utils
{
    public class TrayManager : IDisposable
    {
        private readonly Form _form;
        private readonly NotifyIcon _trayIcon;
        private readonly ContextMenuStrip _trayMenu;

        // ─── Constructor ───────────────────────────────────────────────────
        public TrayManager(Form form)
        {
            _form = form;

            _trayMenu = new ContextMenuStrip();
            _trayMenu.Items.Add("Show", null, (s, e) => ShowFormFromTray());
            _trayMenu.Items.Add("Exit", null, (s, e) => ExitApplication());

            _trayIcon = new NotifyIcon
            {
                Text = "Azeu Services V2",
                Icon = SystemIcons.Application, // Replace with your own icon
                ContextMenuStrip = _trayMenu,
                Visible = false
            };

            _trayIcon.DoubleClick += (s, e) => ShowFormFromTray();
        }

        // ─── Public Methods ────────────────────────────────────────────────

        /// <summary>Hides the form and shows the tray icon with a balloon tip.</summary>
        public void HideFormToTray()
        {
            _form.Hide();
            _trayIcon.Visible = true;
            _trayIcon.ShowBalloonTip(
                timeout: 2000,
                tipTitle: "Azeu Services V2",
                tipText: "App minimized to tray. Double-click to restore.",
                tipIcon: ToolTipIcon.Info
            );
        }

        /// <summary>Restores the form from the tray.</summary>
        public void ShowFormFromTray()
        {
            _form.Show();
            _form.WindowState = FormWindowState.Normal;
            _form.BringToFront();
            _trayIcon.Visible = false;
        }

        /// <summary>Fully exits the application.</summary>
        public void ExitApplication()
        {
            _trayIcon.Visible = false;
            Application.Exit();
        }

        /// <summary>Replaces the default icon with a custom one.</summary>
        public void SetIcon(Icon icon)
        {
            _trayIcon.Icon = icon;
        }

        /// <summary>Replaces the default tooltip text.</summary>
        public void SetTooltip(string text)
        {
            _trayIcon.Text = text;
        }

        // ─── Dispose ───────────────────────────────────────────────────────
        public void Dispose()
        {
            _trayIcon?.Dispose();
            _trayMenu?.Dispose();
        }
    }
}