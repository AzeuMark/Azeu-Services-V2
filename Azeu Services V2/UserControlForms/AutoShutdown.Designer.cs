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
            azeuPanel9 = new AzeuComponents.AzeuPanel();
            backgroundPanel = new Panel();
            backgroundPanel.SuspendLayout();
            SuspendLayout();
            // 
            // azeuPanel9
            // 
            azeuPanel9.AutoScroll = true;
            azeuPanel9.BackgroundColor = Color.Silver;
            azeuPanel9.BorderColor = Color.FromArgb(80, 80, 100);
            azeuPanel9.Dock = DockStyle.Right;
            azeuPanel9.GradientColor.Color1 = Color.FromArgb(30, 30, 50);
            azeuPanel9.GradientColor.Color2 = Color.FromArgb(20, 20, 35);
            azeuPanel9.Location = new Point(658, 0);
            azeuPanel9.Margin = new Padding(0);
            azeuPanel9.MaximumSize = new Size(62, 0);
            azeuPanel9.MinimumSize = new Size(62, 0);
            azeuPanel9.Name = "azeuPanel9";
            azeuPanel9.ShadowColor = Color.FromArgb(80, 0, 0, 0);
            azeuPanel9.Size = new Size(62, 434);
            azeuPanel9.TabIndex = 12;
            azeuPanel9.Visible = false;
            // 
            // backgroundPanel
            // 
            backgroundPanel.Controls.Add(azeuPanel9);
            backgroundPanel.Dock = DockStyle.Fill;
            backgroundPanel.Location = new Point(0, 0);
            backgroundPanel.Name = "backgroundPanel";
            backgroundPanel.Size = new Size(720, 434);
            backgroundPanel.TabIndex = 34;
            // 
            // AutoShutdown
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 22, 28);
            Controls.Add(backgroundPanel);
            MaximumSize = new Size(720, 0);
            Name = "AutoShutdown";
            Size = new Size(720, 434);
            Load += AutoShutdown_Load;
            backgroundPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private AzeuComponents.AzeuPanel azeuPanel9;
        private Panel backgroundPanel;
    }
}
