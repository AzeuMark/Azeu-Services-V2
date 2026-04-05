namespace Azeu_Services_V2.UserControlForms
{
    partial class Home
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
            button1 = new Button();
            comboBox1 = new ComboBox();
            azeuPanel1 = new AzeuComponents.AzeuPanel();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(447, 243);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(250, 234);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 1;
            // 
            // azeuPanel1
            // 
            azeuPanel1.AutoScroll = true;
            azeuPanel1.BackgroundColor = Color.FromArgb(30, 30, 40);
            azeuPanel1.BorderColor = Color.LawnGreen;
            azeuPanel1.BorderRounded = true;
            azeuPanel1.BorderStroke.StrokeBottom = true;
            azeuPanel1.BorderStroke.StrokeLeft = true;
            azeuPanel1.BorderStroke.StrokeRight = true;
            azeuPanel1.BorderStrokeAmount = 2F;
            azeuPanel1.GradientColor.Color1 = Color.FromArgb(30, 30, 50);
            azeuPanel1.GradientColor.Color2 = Color.FromArgb(20, 20, 35);
            azeuPanel1.Location = new Point(108, 28);
            azeuPanel1.Name = "azeuPanel1";
            azeuPanel1.Padding = new Padding(1);
            azeuPanel1.ShadowColor = Color.FromArgb(80, 0, 0, 0);
            azeuPanel1.Size = new Size(317, 169);
            azeuPanel1.TabIndex = 2;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 22, 28);
            Controls.Add(azeuPanel1);
            Controls.Add(comboBox1);
            Controls.Add(button1);
            Name = "Home";
            Size = new Size(720, 434);
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private ComboBox comboBox1;
        private AzeuComponents.AzeuPanel azeuPanel1;
    }
}
