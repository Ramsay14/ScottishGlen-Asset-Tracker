namespace ScottishGlen_Asset_Tracker
{
    partial class Dashboard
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
            this.navMenu1 = new ScottishGlen_Asset_Tracker.NavMenu();
            this.SuspendLayout();
            // 
            // navMenu1
            // 
            this.navMenu1.ForeColor = System.Drawing.Color.SlateBlue;
            this.navMenu1.Location = new System.Drawing.Point(0, 0);
            this.navMenu1.Name = "navMenu1";
            this.navMenu1.Size = new System.Drawing.Size(200, 500);
            this.navMenu1.TabIndex = 0;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 501);
            this.Controls.Add(this.navMenu1);
            this.Name = "Dashboard";
            this.Text = "Dashboard";
            this.ResumeLayout(false);

        }

        #endregion

        private NavMenu navMenu1;
    }
}