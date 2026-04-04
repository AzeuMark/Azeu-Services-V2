namespace Azeu_Services_V2
{
    partial class Form1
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
            AzeuComponents.AzeuMenuItem azeuMenuItem1 = new AzeuComponents.AzeuMenuItem();
            AzeuComponents.AzeuMenuItem azeuMenuItem2 = new AzeuComponents.AzeuMenuItem();
            AzeuComponents.AzeuMenuItem azeuMenuItem3 = new AzeuComponents.AzeuMenuItem();
            topPanel = new Panel();
            panel3 = new Panel();
            azeuButton2 = new AzeuComponents.AzeuButton();
            azeuButton1 = new AzeuComponents.AzeuButton();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            panel4 = new Panel();
            label2 = new Label();
            azeuSidePanel2 = new AzeuComponents.AzeuSidePanel();
            backgroundPanel = new Panel();
            mainPanel = new Panel();
            panel1 = new Panel();
            selectedLabel = new Label();
            topPanel.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel4.SuspendLayout();
            backgroundPanel.SuspendLayout();
            panel1.SuspendLayout();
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
            topPanel.Size = new Size(748, 52);
            topPanel.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(azeuButton2);
            panel3.Controls.Add(azeuButton1);
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(612, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(136, 52);
            panel3.TabIndex = 1;
            // 
            // azeuButton2
            // 
            azeuButton2.AzeuBaseColor = Color.Transparent;
            azeuButton2.AzeuDisabledColor = Color.FromArgb(180, 130, 135);
            azeuButton2.AzeuHoverColor = Color.FromArgb(200, 35, 51);
            azeuButton2.AzeuPressedColor = Color.FromArgb(165, 29, 42);
            azeuButton2.AzeuStroke = false;
            azeuButton2.AzeuStrokeColor = Color.FromArgb(185, 45, 58);
            azeuButton2.AzeuTextColor = Color.Snow;
            azeuButton2.AzeuTextDisabledColor = Color.FromArgb(210, 190, 192);
            azeuButton2.BackColor = Color.Transparent;
            azeuButton2.Font = new Font("Segoe UI", 10F);
            azeuButton2.ForeColor = Color.CornflowerBlue;
            azeuButton2.ImageFillColor = Color.Empty;
            azeuButton2.ImageSelected = Properties.Resources.minimize2;
            azeuButton2.ImageSize = new Size(20, 20);
            azeuButton2.Location = new Point(48, 6);
            azeuButton2.MinimumSize = new Size(40, 30);
            azeuButton2.Name = "azeuButton2";
            azeuButton2.SelectedPalette = AzeuComponents.AzeuColorPalette.Custom;
            azeuButton2.Size = new Size(40, 40);
            azeuButton2.TabIndex = 1;
            azeuButton2.Click += minimizeAppBtn;
            // 
            // azeuButton1
            // 
            azeuButton1.AzeuBaseColor = Color.Transparent;
            azeuButton1.AzeuDisabledColor = Color.FromArgb(180, 130, 135);
            azeuButton1.AzeuHoverColor = Color.FromArgb(200, 35, 51);
            azeuButton1.AzeuPressedColor = Color.FromArgb(165, 29, 42);
            azeuButton1.AzeuStroke = false;
            azeuButton1.AzeuStrokeColor = Color.FromArgb(185, 45, 58);
            azeuButton1.AzeuTextColor = Color.Snow;
            azeuButton1.AzeuTextDisabledColor = Color.FromArgb(210, 190, 192);
            azeuButton1.BackColor = Color.Transparent;
            azeuButton1.Font = new Font("Segoe UI", 10F);
            azeuButton1.ForeColor = Color.CornflowerBlue;
            azeuButton1.ImageFillColor = Color.Empty;
            azeuButton1.ImageSelected = Properties.Resources.close;
            azeuButton1.ImageSize = new Size(20, 20);
            azeuButton1.Location = new Point(93, 6);
            azeuButton1.MinimumSize = new Size(40, 30);
            azeuButton1.Name = "azeuButton1";
            azeuButton1.SelectedPalette = AzeuComponents.AzeuColorPalette.Custom;
            azeuButton1.Size = new Size(40, 40);
            azeuButton1.TabIndex = 0;
            azeuButton1.MouseDown += closeBtnMouseDown;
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
            panel4.Size = new Size(748, 52);
            panel4.TabIndex = 3;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(66, 7);
            label2.Name = "label2";
            label2.Size = new Size(538, 37);
            label2.TabIndex = 1;
            label2.Text = "Azeu Services";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // azeuSidePanel2
            // 
            azeuSidePanel2.BackColor = Color.FromArgb(31, 41, 51);
            azeuSidePanel2.BadgeBackColor = Color.FromArgb(239, 67, 67);
            azeuSidePanel2.BadgeFont = null;
            azeuSidePanel2.BadgeTextColor = Color.White;
            azeuSidePanel2.CategoryFont = null;
            azeuSidePanel2.CategoryTextColor = Color.FromArgb(120, 120, 140);
            azeuSidePanel2.CollapsedWidth = 40;
            azeuSidePanel2.ContentPadding = new Padding(8);
            azeuSidePanel2.Dock = DockStyle.Left;
            azeuSidePanel2.ExpandedWidth = 160;
            azeuSidePanel2.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            azeuSidePanel2.FooterBackColor = Color.FromArgb(35, 35, 48);
            azeuSidePanel2.FooterBorderColor = Color.FromArgb(50, 50, 65);
            azeuSidePanel2.GradientEndColor = Color.FromArgb(20, 20, 35);
            azeuSidePanel2.GradientStartColor = Color.FromArgb(30, 30, 50);
            azeuSidePanel2.HeaderBackColor = Color.FromArgb(39, 51, 63);
            azeuSidePanel2.HeaderBorderColor = Color.FromArgb(78, 102, 126);
            azeuSidePanel2.HeaderFont = new Font("Arial", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            azeuSidePanel2.HeaderText = "   MENU";
            azeuSidePanel2.HeaderTextColor = Color.White;
            azeuSidePanel2.IconTextSpacing = 20;
            azeuSidePanel2.ItemBackColor = Color.Transparent;
            azeuSidePanel2.ItemCornerRadius = 7;
            azeuSidePanel2.ItemFont = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            azeuSidePanel2.ItemHoverColor = Color.FromArgb(45, 45, 60);
            azeuSidePanel2.ItemIconColor = Color.FromArgb(239, 67, 67);
            azeuSidePanel2.ItemIconHoverColor = Color.White;
            azeuSidePanel2.ItemIconSelectedColor = Color.White;
            azeuSidePanel2.ItemPadding = new Padding(10, 8, 10, 8);
            azeuSidePanel2.ItemPressedColor = Color.FromArgb(55, 55, 75);
            azeuMenuItem1.BackColorOverride = Color.Empty;
            azeuMenuItem1.Icon = Properties.Resources.home;
            azeuMenuItem1.IconColorOverride = Color.Empty;
            azeuMenuItem1.IsSelected = true;
            azeuMenuItem1.Tag = "";
            azeuMenuItem1.Text = "Home";
            azeuMenuItem1.TextColorOverride = Color.Empty;
            azeuMenuItem1.UserData = null;
            azeuMenuItem2.BackColorOverride = Color.Empty;
            azeuMenuItem2.Icon = Properties.Resources.power_off;
            azeuMenuItem2.IconColorOverride = Color.Empty;
            azeuMenuItem2.Tag = "";
            azeuMenuItem2.Text = "Auto Shutdown";
            azeuMenuItem2.TextColorOverride = Color.Empty;
            azeuMenuItem2.UserData = null;
            azeuMenuItem3.BackColorOverride = Color.Empty;
            azeuMenuItem3.Icon = Properties.Resources.settings;
            azeuMenuItem3.IconColorOverride = Color.Empty;
            azeuMenuItem3.Tag = "";
            azeuMenuItem3.Text = "Settings";
            azeuMenuItem3.TextColorOverride = Color.Empty;
            azeuMenuItem3.UserData = null;
            azeuSidePanel2.Items.Add(azeuMenuItem1);
            azeuSidePanel2.Items.Add(azeuMenuItem2);
            azeuSidePanel2.Items.Add(azeuMenuItem3);
            azeuSidePanel2.ItemSelectedColor = Color.FromArgb(239, 67, 67);
            azeuSidePanel2.ItemSpacing = 3;
            azeuSidePanel2.ItemTextColor = Color.FromArgb(200, 200, 210);
            azeuSidePanel2.ItemTextDisabledColor = Color.FromArgb(100, 100, 110);
            azeuSidePanel2.ItemTextHoverColor = Color.White;
            azeuSidePanel2.ItemTextSelectedColor = Color.White;
            azeuSidePanel2.Location = new Point(0, 52);
            azeuSidePanel2.MinimumSize = new Size(60, 200);
            azeuSidePanel2.Name = "azeuSidePanel2";
            azeuSidePanel2.PanelBackColor = Color.FromArgb(30, 30, 40);
            azeuSidePanel2.PanelBorderColor = Color.FromArgb(128, 128, 157);
            azeuSidePanel2.PanelBorderThickness = 1;
            azeuSidePanel2.PanelState = AzeuComponents.AzeuPanelState.Collapsed;
            azeuSidePanel2.ResizeGripColor = Color.FromArgb(80, 255, 255, 255);
            azeuSidePanel2.ResizeMinWidth = 40;
            azeuSidePanel2.RippleColor = Color.FromArgb(60, 255, 255, 255);
            azeuSidePanel2.ScrollbarColor = Color.FromArgb(80, 255, 255, 255);
            azeuSidePanel2.ScrollbarHoverColor = Color.FromArgb(150, 255, 255, 255);
            azeuSidePanel2.SelectedIndex = 0;
            azeuSidePanel2.SelectedItem = azeuMenuItem1;
            azeuSidePanel2.SelectionIndicatorColor = Color.FromArgb(237, 49, 49);
            azeuSidePanel2.SeparatorColor = Color.FromArgb(55, 55, 70);
            azeuSidePanel2.SeparatorLabelColor = Color.FromArgb(120, 120, 140);
            azeuSidePanel2.SeparatorLabelFont = null;
            azeuSidePanel2.ShadowColor = Color.FromArgb(60, 0, 0, 0);
            azeuSidePanel2.Size = new Size(60, 394);
            azeuSidePanel2.TabIndex = 3;
            azeuSidePanel2.Text = "azeuSidePanel2";
            azeuSidePanel2.ToggleButtonColor = Color.FromArgb(50, 50, 65);
            azeuSidePanel2.ToggleButtonHoverColor = Color.FromArgb(239, 67, 67);
            azeuSidePanel2.ToggleButtonIconColor = Color.MistyRose;
            azeuSidePanel2.ItemClick += sidePanelItemClick;
            // 
            // backgroundPanel
            // 
            backgroundPanel.BackColor = Color.FromArgb(31, 41, 51);
            backgroundPanel.Controls.Add(mainPanel);
            backgroundPanel.Dock = DockStyle.Fill;
            backgroundPanel.Location = new Point(0, 52);
            backgroundPanel.Name = "backgroundPanel";
            backgroundPanel.Size = new Size(748, 394);
            backgroundPanel.TabIndex = 4;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(23, 31, 38);
            mainPanel.Location = new Point(60, 48);
            mainPanel.Margin = new Padding(0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(688, 346);
            mainPanel.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(31, 41, 51);
            panel1.Controls.Add(selectedLabel);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(60, 52);
            panel1.MaximumSize = new Size(0, 60);
            panel1.MinimumSize = new Size(0, 9);
            panel1.Name = "panel1";
            panel1.Size = new Size(688, 45);
            panel1.TabIndex = 0;
            // 
            // selectedLabel
            // 
            selectedLabel.BackColor = Color.Transparent;
            selectedLabel.Dock = DockStyle.Fill;
            selectedLabel.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            selectedLabel.ForeColor = Color.SeaShell;
            selectedLabel.Location = new Point(0, 0);
            selectedLabel.Name = "selectedLabel";
            selectedLabel.Padding = new Padding(10, 0, 0, 0);
            selectedLabel.Size = new Size(688, 45);
            selectedLabel.TabIndex = 4;
            selectedLabel.Text = "Home";
            selectedLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(31, 41, 80);
            ClientSize = new Size(748, 446);
            Controls.Add(panel1);
            Controls.Add(azeuSidePanel2);
            Controls.Add(backgroundPanel);
            Controls.Add(topPanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            topPanel.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel4.ResumeLayout(false);
            backgroundPanel.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel topPanel;
        private Panel panel2;
        private Label label2;
        private Panel panel3;
        private PictureBox pictureBox1;
        private Panel panel4;
        private AzeuComponents.AzeuButton azeuButton1;
        private AzeuComponents.AzeuButton azeuButton2;
        private AzeuComponents.AzeuSidePanel azeuSidePanel2;
        private Panel backgroundPanel;
        private Panel panel1;
        private Label selectedLabel;
        private Panel mainPanel;
    }
}