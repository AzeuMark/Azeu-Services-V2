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
        public Form1()
        {
            InitializeComponent();

            // Form styling
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;

            // Apply rounded corners + visible border (with automatic padding so border stays visible)
            RoundForm.ApplyRoundedness(this);

            // Make the title bar (topPanel) draggable
            DraggableForm.MakeDraggable(topPanel);

            //Application.ApplicationExit += (s, e) => MessageBox.Show("App is exiting!");
            //this.FormClosed += (s, e) => MessageBox.Show("Form1 closed!");
            //MessageBox.Show(Application.OpenForms.Count.ToString());
        }

        private void closeAppBtn(object sender, EventArgs e)
        {
            GlobalData.checkDeployment(this);
        }

        private void minimizeAppBtn(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}