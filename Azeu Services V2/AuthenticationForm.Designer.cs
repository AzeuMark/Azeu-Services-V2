namespace Azeu_Services_V2
{
    partial class AuthenticationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            topPanel = new Panel();
            panel3 = new Panel();
            azeuLoginCloseBtn = new AzeuComponents.AzeuButton();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            panel4 = new Panel();
            label2 = new Label();
            passwordBox = new AzeuComponents.AzeuTextBox();
            label1 = new Label();
            azeuButton1 = new AzeuComponents.AzeuButton();
            topPanel.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(239, 67, 67);
            topPanel.Controls.Add(panel3);
            topPanel.Controls.Add(panel2);
            topPanel.Controls.Add(panel4);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(401, 52);
            topPanel.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.Controls.Add(azeuLoginCloseBtn);
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(323, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(78, 52);
            panel3.TabIndex = 1;
            // 
            // azeuLoginCloseBtn
            // 
            azeuLoginCloseBtn.AzeuBaseColor = Color.Transparent;
            azeuLoginCloseBtn.AzeuDisabledColor = Color.FromArgb(180, 130, 135);
            azeuLoginCloseBtn.AzeuHoverColor = Color.FromArgb(200, 35, 51);
            azeuLoginCloseBtn.AzeuPressedColor = Color.FromArgb(165, 29, 42);
            azeuLoginCloseBtn.AzeuStroke = false;
            azeuLoginCloseBtn.AzeuStrokeColor = Color.FromArgb(185, 45, 58);
            azeuLoginCloseBtn.AzeuTextColor = Color.Snow;
            azeuLoginCloseBtn.AzeuTextDisabledColor = Color.FromArgb(210, 190, 192);
            azeuLoginCloseBtn.BackColor = Color.Transparent;
            azeuLoginCloseBtn.Font = new Font("Segoe UI", 10F);
            azeuLoginCloseBtn.ForeColor = Color.CornflowerBlue;
            azeuLoginCloseBtn.ImageFillColor = Color.Empty;
            azeuLoginCloseBtn.ImageSelected = Properties.Resources.close;
            azeuLoginCloseBtn.ImageSize = new Size(20, 20);
            azeuLoginCloseBtn.Location = new Point(31, 6);
            azeuLoginCloseBtn.MinimumSize = new Size(40, 30);
            azeuLoginCloseBtn.Name = "azeuLoginCloseBtn";
            azeuLoginCloseBtn.SelectedPalette = AzeuComponents.AzeuColorPalette.Custom;
            azeuLoginCloseBtn.Size = new Size(40, 40);
            azeuLoginCloseBtn.TabIndex = 0;
            azeuLoginCloseBtn.MouseDown += closeFormBtn;
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(62, 52);
            panel2.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.main_icon;
            pictureBox1.Location = new Point(13, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel4
            // 
            panel4.Controls.Add(label2);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(401, 52);
            panel4.TabIndex = 3;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(66, 7);
            label2.Name = "label2";
            label2.Size = new Size(234, 37);
            label2.TabIndex = 1;
            label2.Text = "LOGIN - Azeu Services";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // passwordBox
            // 
            passwordBox.BackColor = Color.Transparent;
            passwordBox.BackgroundColor = SystemColors.InactiveBorder;
            passwordBox.BackgroundDisabledColor = Color.FromArgb(245, 245, 245);
            passwordBox.BackgroundFocusColor = Color.White;
            passwordBox.CharacterCountColor = Color.FromArgb(120, 120, 120);
            passwordBox.ClearButtonColor = Color.FromArgb(160, 160, 160);
            passwordBox.ClearButtonHoverColor = Color.FromArgb(220, 53, 69);
            passwordBox.Font = new Font("Segoe UI", 10.5F);
            passwordBox.IconSize = new Size(18, 18);
            passwordBox.IconTintColor = Color.FromArgb(120, 120, 120);
            passwordBox.IsPassword = true;
            passwordBox.Location = new Point(50, 102);
            passwordBox.MinimumSize = new Size(100, 30);
            passwordBox.Name = "passwordBox";
            passwordBox.PasswordToggleColor = Color.FromArgb(120, 120, 120);
            passwordBox.PasswordToggleHoverColor = Color.FromArgb(74, 144, 226);
            passwordBox.PlaceholderColor = Color.Lime;
            passwordBox.PlaceholderText = "asdasdas";
            passwordBox.Roundedness = 7;
            passwordBox.ShowClearButton = true;
            passwordBox.Size = new Size(207, 37);
            passwordBox.StrokeAmount = 1;
            passwordBox.StrokeColor = Color.FromArgb(180, 180, 180);
            passwordBox.StrokeErrorColor = Color.FromArgb(239, 67, 67);
            passwordBox.StrokeFocusColor = Color.FromArgb(220, 53, 69);
            passwordBox.StrokeHoverColor = Color.FromArgb(200, 35, 51);
            passwordBox.TabIndex = 2;
            passwordBox.TextColor = SystemColors.InfoText;
            passwordBox.TextDisabledColor = Color.FromArgb(160, 160, 160);
            passwordBox.EnterPressed += passwordBox_EnterPressed;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Gainsboro;
            label1.Location = new Point(0, 53);
            label1.Name = "label1";
            label1.Size = new Size(401, 37);
            label1.TabIndex = 3;
            label1.Text = "Enter authorization password to continue";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // azeuButton1
            // 
            azeuButton1.AzeuBaseColor = Color.FromArgb(239, 67, 67);
            azeuButton1.AzeuDisabledColor = Color.FromArgb(180, 130, 135);
            azeuButton1.AzeuHoverColor = Color.FromArgb(200, 35, 51);
            azeuButton1.AzeuPressedColor = Color.FromArgb(165, 29, 42);
            azeuButton1.AzeuRoundedness = 7;
            azeuButton1.AzeuStrokeColor = Color.FromArgb(185, 45, 58);
            azeuButton1.AzeuStrokeThickness = 1;
            azeuButton1.AzeuTextColor = Color.White;
            azeuButton1.AzeuTextDisabledColor = Color.FromArgb(210, 190, 192);
            azeuButton1.BackColor = Color.Transparent;
            azeuButton1.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            azeuButton1.ImageFillColor = Color.Empty;
            azeuButton1.ImageSize = new Size(20, 20);
            azeuButton1.Location = new Point(263, 102);
            azeuButton1.MinimumSize = new Size(40, 30);
            azeuButton1.Name = "azeuButton1";
            azeuButton1.SelectedPalette = AzeuComponents.AzeuColorPalette.Custom;
            azeuButton1.Size = new Size(87, 37);
            azeuButton1.TabIndex = 4;
            azeuButton1.Text = "LOGIN";
            azeuButton1.MouseDown += loginBtn;
            // 
            // AuthenticationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(31, 41, 51);
            ClientSize = new Size(401, 161);
            Controls.Add(azeuButton1);
            Controls.Add(label1);
            Controls.Add(passwordBox);
            Controls.Add(topPanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AuthenticationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AuthenticationForm";
            topPanel.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel topPanel;
        private Panel panel3;
        private AzeuComponents.AzeuButton azeuLoginCloseBtn;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Panel panel4;
        private Label label2;
        private AzeuComponents.AzeuTextBox passwordBox;
        private Label label1;
        private AzeuComponents.AzeuButton azeuButton1;
    }
}