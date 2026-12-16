namespace ScottishGlen_Asset_Tracker
{
    partial class NavMenu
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
            this.pnlNav = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnVuln = new System.Windows.Forms.Button();
            this.btnEmployees = new System.Windows.Forms.Button();
            this.btnLink = new System.Windows.Forms.Button();
            this.btnSoftware = new System.Windows.Forms.Button();
            this.btnHardware = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pnlNav.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlNav
            // 
            this.pnlNav.AutoSize = true;
            this.pnlNav.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlNav.BackColor = System.Drawing.Color.DimGray;
            this.pnlNav.Controls.Add(this.btnLogout);
            this.pnlNav.Controls.Add(this.btnVuln);
            this.pnlNav.Controls.Add(this.btnEmployees);
            this.pnlNav.Controls.Add(this.btnLink);
            this.pnlNav.Controls.Add(this.btnSoftware);
            this.pnlNav.Controls.Add(this.btnHardware);
            this.pnlNav.Controls.Add(this.btnDashboard);
            this.pnlNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNav.ForeColor = System.Drawing.Color.White;
            this.pnlNav.Location = new System.Drawing.Point(0, 0);
            this.pnlNav.Name = "pnlNav";
            this.pnlNav.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.pnlNav.Size = new System.Drawing.Size(200, 500);
            this.pnlNav.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.DimGray;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 442);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 38);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnVuln
            // 
            this.btnVuln.FlatAppearance.BorderSize = 0;
            this.btnVuln.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVuln.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVuln.ForeColor = System.Drawing.Color.White;
            this.btnVuln.Location = new System.Drawing.Point(0, 199);
            this.btnVuln.Name = "btnVuln";
            this.btnVuln.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnVuln.Size = new System.Drawing.Size(200, 30);
            this.btnVuln.TabIndex = 6;
            this.btnVuln.Text = "Vulnerabilities";
            this.btnVuln.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVuln.UseVisualStyleBackColor = true;
            this.btnVuln.Click += new System.EventHandler(this.btnVulnerabilities_Click);
            // 
            // btnEmployees
            // 
            this.btnEmployees.FlatAppearance.BorderSize = 0;
            this.btnEmployees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmployees.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmployees.ForeColor = System.Drawing.Color.White;
            this.btnEmployees.Location = new System.Drawing.Point(0, 163);
            this.btnEmployees.Name = "btnEmployees";
            this.btnEmployees.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnEmployees.Size = new System.Drawing.Size(200, 30);
            this.btnEmployees.TabIndex = 5;
            this.btnEmployees.Text = "Employees";
            this.btnEmployees.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEmployees.UseVisualStyleBackColor = true;
            this.btnEmployees.Click += new System.EventHandler(this.btnEmployees_Click);
            // 
            // btnLink
            // 
            this.btnLink.FlatAppearance.BorderSize = 0;
            this.btnLink.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLink.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLink.ForeColor = System.Drawing.Color.White;
            this.btnLink.Location = new System.Drawing.Point(0, 127);
            this.btnLink.Name = "btnLink";
            this.btnLink.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnLink.Size = new System.Drawing.Size(200, 30);
            this.btnLink.TabIndex = 4;
            this.btnLink.Text = "Link Assets";
            this.btnLink.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLink.UseVisualStyleBackColor = true;
            this.btnLink.Click += new System.EventHandler(this.btnLinkAssets_Click);
            // 
            // btnSoftware
            // 
            this.btnSoftware.FlatAppearance.BorderSize = 0;
            this.btnSoftware.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSoftware.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSoftware.ForeColor = System.Drawing.Color.White;
            this.btnSoftware.Location = new System.Drawing.Point(0, 91);
            this.btnSoftware.Name = "btnSoftware";
            this.btnSoftware.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnSoftware.Size = new System.Drawing.Size(200, 30);
            this.btnSoftware.TabIndex = 3;
            this.btnSoftware.Text = "Software Assets";
            this.btnSoftware.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSoftware.UseVisualStyleBackColor = true;
            this.btnSoftware.Click += new System.EventHandler(this.btnSoftwareAssets_Click);
            // 
            // btnHardware
            // 
            this.btnHardware.FlatAppearance.BorderSize = 0;
            this.btnHardware.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHardware.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHardware.ForeColor = System.Drawing.Color.White;
            this.btnHardware.Location = new System.Drawing.Point(0, 55);
            this.btnHardware.Name = "btnHardware";
            this.btnHardware.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnHardware.Size = new System.Drawing.Size(200, 30);
            this.btnHardware.TabIndex = 2;
            this.btnHardware.Text = "Hardware Assets";
            this.btnHardware.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHardware.UseVisualStyleBackColor = true;
            this.btnHardware.Click += new System.EventHandler(this.btnHardwareAssets_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, 19);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(200, 30);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // NavMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlNav);
            this.ForeColor = System.Drawing.Color.SlateBlue;
            this.Name = "NavMenu";
            this.Size = new System.Drawing.Size(200, 500);
            this.pnlNav.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlNav;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnVuln;
        private System.Windows.Forms.Button btnEmployees;
        private System.Windows.Forms.Button btnLink;
        private System.Windows.Forms.Button btnSoftware;
        private System.Windows.Forms.Button btnHardware;
    }
}
