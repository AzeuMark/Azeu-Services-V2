namespace Azeu_Services_V2.UserControlForms
{
    partial class AutoShutdown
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label2 = new Label();
            passwordBox = new AzeuComponents.AzeuTextBox();
            label1 = new Label();
            azeuPanel1 = new AzeuComponents.AzeuPanel();
            azeuPanel2 = new AzeuComponents.AzeuPanel();
            label3 = new Label();
            azeuTextBox1 = new AzeuComponents.AzeuTextBox();
            azeuPanel3 = new AzeuComponents.AzeuPanel();
            azeuPanel1.SuspendLayout();
            azeuPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Dock = DockStyle.Left;
            label2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Silver;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Padding = new Padding(10, 0, 0, 0);
            label2.Size = new Size(155, 40);
            label2.TabIndex = 11;
            label2.Text = "Current Password:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // passwordBox
            // 
            passwordBox.BackColor = Color.Transparent;
            passwordBox.BackgroundColor = Color.FromArgb(36, 38, 43);
            passwordBox.BackgroundDisabledColor = Color.FromArgb(245, 245, 245);
            passwordBox.BackgroundFocusColor = Color.FromArgb(38, 30, 36);
            passwordBox.CharacterCountColor = Color.FromArgb(120, 120, 120);
            passwordBox.ClearButtonColor = Color.FromArgb(160, 160, 160);
            passwordBox.ClearButtonHoverColor = Color.FromArgb(220, 53, 69);
            passwordBox.Font = new Font("Segoe UI", 10.5F);
            passwordBox.IconSize = new Size(18, 18);
            passwordBox.IconTintColor = Color.FromArgb(120, 120, 120);
            passwordBox.InnerPaddingBottom = 0;
            passwordBox.InnerPaddingLeft = 10;
            passwordBox.InnerPaddingRight = 10;
            passwordBox.InnerPaddingTop = 2;
            passwordBox.IsPassword = true;
            passwordBox.Location = new Point(272, 7);
            passwordBox.MinimumSize = new Size(200, 25);
            passwordBox.Name = "passwordBox";
            passwordBox.PasswordToggleColor = Color.FromArgb(120, 120, 120);
            passwordBox.PasswordToggleHoverColor = Color.Black;
            passwordBox.PlaceholderColor = Color.Lime;
            passwordBox.PlaceholderText = "asdasdas";
            passwordBox.Roundedness = 5;
            passwordBox.ShowClearButton = true;
            passwordBox.ShowFocusIndicator = false;
            passwordBox.ShowPasswordToggle = false;
            passwordBox.Size = new Size(335, 26);
            passwordBox.StrokeAmount = 1;
            passwordBox.StrokeColor = Color.FromArgb(64, 64, 64);
            passwordBox.StrokeErrorColor = Color.FromArgb(239, 67, 67);
            passwordBox.StrokeFocusColor = Color.FromArgb(220, 53, 69);
            passwordBox.StrokeHoverColor = Color.FromArgb(200, 35, 51);
            passwordBox.TabIndex = 10;
            passwordBox.TextColor = SystemColors.ControlLight;
            passwordBox.TextDisabledColor = Color.FromArgb(160, 160, 160);
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(221, 73, 58);
            label1.Location = new Point(0, 6);
            label1.Name = "label1";
            label1.Padding = new Padding(25, 0, 0, 0);
            label1.Size = new Size(201, 29);
            label1.TabIndex = 9;
            label1.Text = "LOGIN CREDENTIALS";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // azeuPanel1
            // 
            azeuPanel1.BackgroundColor = Color.FromArgb(22, 23, 29);
            azeuPanel1.BorderColor = Color.Silver;
            azeuPanel1.BorderRounded = true;
            azeuPanel1.BorderRoundLocation.RoundedTopLeft = true;
            azeuPanel1.BorderRoundLocation.RoundedTopRight = true;
            azeuPanel1.BorderRoundRadius = 8;
            azeuPanel1.BorderStroke.StrokeBottom = true;
            azeuPanel1.BorderStroke.StrokeLeft = true;
            azeuPanel1.BorderStroke.StrokeRight = true;
            azeuPanel1.BorderStroke.StrokeTop = true;
            azeuPanel1.Controls.Add(label2);
            azeuPanel1.Controls.Add(passwordBox);
            azeuPanel1.ForeColor = Color.Transparent;
            azeuPanel1.GradientColor.Color1 = Color.FromArgb(30, 30, 50);
            azeuPanel1.GradientColor.Color2 = Color.FromArgb(20, 20, 35);
            azeuPanel1.Location = new Point(32, 38);
            azeuPanel1.Name = "azeuPanel1";
            azeuPanel1.ShadowColor = Color.FromArgb(80, 0, 0, 0);
            azeuPanel1.Size = new Size(620, 40);
            azeuPanel1.TabIndex = 12;
            // 
            // azeuPanel2
            // 
            azeuPanel2.BackgroundColor = Color.FromArgb(22, 23, 29);
            azeuPanel2.BorderColor = Color.Silver;
            azeuPanel2.BorderRounded = true;
            azeuPanel2.BorderRoundLocation.RoundedBottomLeft = true;
            azeuPanel2.BorderRoundLocation.RoundedBottomRight = true;
            azeuPanel2.BorderRoundRadius = 8;
            azeuPanel2.BorderStroke.StrokeBottom = true;
            azeuPanel2.BorderStroke.StrokeLeft = true;
            azeuPanel2.BorderStroke.StrokeRight = true;
            azeuPanel2.BorderStroke.StrokeTop = true;
            azeuPanel2.Controls.Add(label3);
            azeuPanel2.Controls.Add(azeuTextBox1);
            azeuPanel2.ForeColor = Color.Transparent;
            azeuPanel2.GradientColor.Color1 = Color.FromArgb(30, 30, 50);
            azeuPanel2.GradientColor.Color2 = Color.FromArgb(20, 20, 35);
            azeuPanel2.Location = new Point(32, 77);
            azeuPanel2.Name = "azeuPanel2";
            azeuPanel2.ShadowColor = Color.FromArgb(80, 0, 0, 0);
            azeuPanel2.Size = new Size(620, 40);
            azeuPanel2.TabIndex = 13;
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Dock = DockStyle.Left;
            label3.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Silver;
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Padding = new Padding(10, 0, 0, 0);
            label3.Size = new Size(155, 40);
            label3.TabIndex = 11;
            label3.Text = "Current Password:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // azeuTextBox1
            // 
            azeuTextBox1.BackColor = Color.Transparent;
            azeuTextBox1.BackgroundColor = Color.FromArgb(36, 38, 43);
            azeuTextBox1.BackgroundDisabledColor = Color.FromArgb(245, 245, 245);
            azeuTextBox1.BackgroundFocusColor = Color.FromArgb(38, 30, 36);
            azeuTextBox1.CharacterCountColor = Color.FromArgb(120, 120, 120);
            azeuTextBox1.ClearButtonColor = Color.FromArgb(160, 160, 160);
            azeuTextBox1.ClearButtonHoverColor = Color.FromArgb(220, 53, 69);
            azeuTextBox1.Font = new Font("Segoe UI", 10.5F);
            azeuTextBox1.IconSize = new Size(18, 18);
            azeuTextBox1.IconTintColor = Color.FromArgb(120, 120, 120);
            azeuTextBox1.InnerPaddingBottom = 0;
            azeuTextBox1.InnerPaddingLeft = 10;
            azeuTextBox1.InnerPaddingRight = 10;
            azeuTextBox1.InnerPaddingTop = 2;
            azeuTextBox1.IsPassword = true;
            azeuTextBox1.Location = new Point(272, 7);
            azeuTextBox1.MinimumSize = new Size(200, 25);
            azeuTextBox1.Name = "azeuTextBox1";
            azeuTextBox1.PasswordToggleColor = Color.FromArgb(120, 120, 120);
            azeuTextBox1.PasswordToggleHoverColor = Color.Black;
            azeuTextBox1.PlaceholderColor = Color.Lime;
            azeuTextBox1.PlaceholderText = "asdasdas";
            azeuTextBox1.Roundedness = 5;
            azeuTextBox1.ShowClearButton = true;
            azeuTextBox1.ShowFocusIndicator = false;
            azeuTextBox1.ShowPasswordToggle = false;
            azeuTextBox1.Size = new Size(335, 26);
            azeuTextBox1.StrokeAmount = 1;
            azeuTextBox1.StrokeColor = Color.FromArgb(64, 64, 64);
            azeuTextBox1.StrokeErrorColor = Color.FromArgb(239, 67, 67);
            azeuTextBox1.StrokeFocusColor = Color.FromArgb(220, 53, 69);
            azeuTextBox1.StrokeHoverColor = Color.FromArgb(200, 35, 51);
            azeuTextBox1.TabIndex = 10;
            azeuTextBox1.TextColor = SystemColors.ControlLight;
            azeuTextBox1.TextDisabledColor = Color.FromArgb(160, 160, 160);
            // 
            // azeuPanel3
            // 
            azeuPanel3.BackgroundColor = Color.FromArgb(30, 30, 40);
            azeuPanel3.BorderColor = Color.FromArgb(80, 80, 100);
            azeuPanel3.GradientBackground = true;
            azeuPanel3.GradientColor.Color1 = Color.FromArgb(221, 73, 58);
            azeuPanel3.GradientColor.Color2 = Color.FromArgb(15, 17, 23);
            azeuPanel3.GradientDirection = AzeuComponents.AzeuGradientDirection.LeftToRight;
            azeuPanel3.ImeMode = ImeMode.NoControl;
            azeuPanel3.Location = new Point(188, 20);
            azeuPanel3.Name = "azeuPanel3";
            azeuPanel3.ShadowColor = Color.FromArgb(80, 0, 0, 0);
            azeuPanel3.Size = new Size(464, 2);
            azeuPanel3.TabIndex = 14;
            // 
            // AutoShutdown
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 22, 28);
            Controls.Add(azeuPanel3);
            Controls.Add(azeuPanel2);
            Controls.Add(azeuPanel1);
            Controls.Add(label1);
            Name = "AutoShutdown";
            Size = new Size(688, 334);
            Load += AutoShutdown_Load;
            azeuPanel1.ResumeLayout(false);
            azeuPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label2;
        private AzeuComponents.AzeuTextBox passwordBox;
        private Label label1;
        private AzeuComponents.AzeuPanel azeuPanel1;
        private AzeuComponents.AzeuPanel azeuPanel2;
        private Label label3;
        private AzeuComponents.AzeuTextBox azeuTextBox1;
        private AzeuComponents.AzeuPanel azeuPanel3;
    }
}
