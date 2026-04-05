using Azeu_Services_V2.Utils;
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
    public partial class AuthenticationForm : Form
    {

        public static AuthenticationForm Instance { get; private set; }

        public AuthenticationForm()
        {
            InitializeComponent();
            Instance = this;

            // Form styling
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;

            // Apply rounded corners + visible border (with automatic padding)
            RoundForm.ApplyRoundedness(this);

            // Make the title bar (topPanel) draggable
            DraggableForm.MakeDraggable(topPanel);
        }

        // ================== Close Button ==================
        private void closeFormBtn(object sender, MouseEventArgs e)
        {
            GlobalData.checkDeployment(this);
        }

        private static int failedAttempts = 0;

        private void loginBtn(object sender, MouseEventArgs e)
        {
            try
            {
                bool success = CredentialStore.ValidatePassword(passwordBox.Text);

                if (success)
                {
                    Form1 form1 = new Form1();
                    form1.Show();
                }
                else
                {
                    failedAttempts++;
                    if (failedAttempts >= 5)
                    {
                        MessageBox.Show("Too many failed attempts. The application will now exit.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        GlobalData.checkDeployment(this);
                    }
                    MessageBox.Show("Incorrect password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Exception caught");
            }
        }

        private void passwordBox_EnterPressed(object sender, EventArgs e)
        {
            loginBtn(sender, new MouseEventArgs(MouseButtons.Left, 1, 0, 0, 0));
        }
    }
}