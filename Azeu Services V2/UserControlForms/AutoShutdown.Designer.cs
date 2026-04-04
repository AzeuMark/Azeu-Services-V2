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
            label1 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SeaShell;
            label1.Location = new Point(189, 68);
            label1.Name = "label1";
            label1.Size = new Size(239, 40);
            label1.TabIndex = 5;
            label1.Text = "AUTO SHUTDOWN";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // AutoShutdown
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(23, 31, 38);
            Controls.Add(label1);
            Name = "AutoShutdown";
            Size = new Size(688, 334);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
    }
}
