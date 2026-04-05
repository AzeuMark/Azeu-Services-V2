using Azeu_Services_V2.UserControlForms;
using Azeu_Services_V2.Utils;
using AzeuComponents;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Azeu_Services_V2
{
    public partial class Form1 : Form
    {

   
        public Form1()
        {
            InitializeComponent();

            // Form styling
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;

            RoundForm.ApplyRoundedness(this);
            DraggableForm.MakeDraggable(topPanel);
            AuthenticationForm.Instance?.Hide();
            //HidePanelScrollbar.EnableHiddenScroll(mainPanel);
            

        }

        private void minimizeAppBtn(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void closeBtnMouseDown(object sender, MouseEventArgs e)
        {
            GlobalData.checkDeployment(this);
        }

        private void showForm(UserControl userControl)
        {
            mainPanel.Controls.Clear();          // Remove current UserControl
            mainPanel.Controls.Add(userControl); // Add the new one
            userControl.Dock = DockStyle.Fill;   // Fill the entire panel
            userControl.BringToFront();          // Make sure it's visible on top\
            userControl.Dock = DockStyle.None;
            userControl.AutoScroll = true;
            selectedLabel.Text = userControl.GetType().Name; // Update the title label
            
        }

        /// HERE

        /// HERE
        private void sidePanelItemClick(object sender, AzeuMenuItemEventArgs e)
        {
            switch (e.Item.Text)
            {
                case "Home":
                    showForm(new Home());
                    break;
                case "Auto Shutdown":
                    showForm(new AutoShutdown());
                    break;
                case "Settings":
                    showForm(new Settings());
                    break;
            }
        }
    }
}