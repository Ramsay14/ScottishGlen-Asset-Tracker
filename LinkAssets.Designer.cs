namespace ScottishGlen_Asset_Tracker
{
    partial class LinkAssets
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LinkAssets));
            this.cmbHardwareAssets = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnLinkAssets = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvAssetsLinked = new System.Windows.Forms.DataGridView();
            this.lblSoftwareAsset = new System.Windows.Forms.Label();
            this.cmbSoftwareAssets = new System.Windows.Forms.ComboBox();
            this.lblHardwareAsset = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.navMenu1 = new ScottishGlen_Asset_Tracker.NavMenu();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssetsLinked)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbHardwareAssets
            // 
            this.cmbHardwareAssets.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHardwareAssets.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbHardwareAssets.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbHardwareAssets.FormattingEnabled = true;
            this.cmbHardwareAssets.Location = new System.Drawing.Point(78, 118);
            this.cmbHardwareAssets.Name = "cmbHardwareAssets";
            this.cmbHardwareAssets.Size = new System.Drawing.Size(327, 25);
            this.cmbHardwareAssets.TabIndex = 0;
            this.cmbHardwareAssets.Tag = "";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnRefresh);
            this.panel1.Controls.Add(this.btnLinkAssets);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dgvAssetsLinked);
            this.panel1.Controls.Add(this.lblSoftwareAsset);
            this.panel1.Controls.Add(this.cmbSoftwareAssets);
            this.panel1.Controls.Add(this.lblHardwareAsset);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cmbHardwareAssets);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(200, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(884, 646);
            this.panel1.TabIndex = 2;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnRefresh.BackgroundImage")));
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(790, 241);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(28, 28);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnLinkAssets
            // 
            this.btnLinkAssets.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnLinkAssets.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLinkAssets.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLinkAssets.ForeColor = System.Drawing.Color.White;
            this.btnLinkAssets.Location = new System.Drawing.Point(454, 169);
            this.btnLinkAssets.Name = "btnLinkAssets";
            this.btnLinkAssets.Size = new System.Drawing.Size(95, 45);
            this.btnLinkAssets.TabIndex = 7;
            this.btnLinkAssets.Text = "Link Assets";
            this.btnLinkAssets.UseVisualStyleBackColor = false;
            this.btnLinkAssets.Click += new System.EventHandler(this.btnLinkAssets_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(75, 247);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 17);
            this.label2.TabIndex = 6;
            this.label2.Text = "Existing Asset Links";
            // 
            // dgvAssetsLinked
            // 
            this.dgvAssetsLinked.AllowUserToAddRows = false;
            this.dgvAssetsLinked.AllowUserToDeleteRows = false;
            this.dgvAssetsLinked.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAssetsLinked.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAssetsLinked.Location = new System.Drawing.Point(78, 276);
            this.dgvAssetsLinked.MultiSelect = false;
            this.dgvAssetsLinked.Name = "dgvAssetsLinked";
            this.dgvAssetsLinked.ReadOnly = true;
            this.dgvAssetsLinked.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAssetsLinked.Size = new System.Drawing.Size(740, 301);
            this.dgvAssetsLinked.TabIndex = 5;
            // 
            // lblSoftwareAsset
            // 
            this.lblSoftwareAsset.AutoSize = true;
            this.lblSoftwareAsset.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoftwareAsset.Location = new System.Drawing.Point(75, 159);
            this.lblSoftwareAsset.Name = "lblSoftwareAsset";
            this.lblSoftwareAsset.Size = new System.Drawing.Size(94, 17);
            this.lblSoftwareAsset.TabIndex = 4;
            this.lblSoftwareAsset.Text = "Software Asset";
            // 
            // cmbSoftwareAssets
            // 
            this.cmbSoftwareAssets.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSoftwareAssets.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbSoftwareAssets.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSoftwareAssets.FormattingEnabled = true;
            this.cmbSoftwareAssets.Location = new System.Drawing.Point(78, 179);
            this.cmbSoftwareAssets.Name = "cmbSoftwareAssets";
            this.cmbSoftwareAssets.Size = new System.Drawing.Size(327, 25);
            this.cmbSoftwareAssets.TabIndex = 3;
            this.cmbSoftwareAssets.Tag = "";
            // 
            // lblHardwareAsset
            // 
            this.lblHardwareAsset.AutoSize = true;
            this.lblHardwareAsset.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHardwareAsset.Location = new System.Drawing.Point(75, 98);
            this.lblHardwareAsset.Name = "lblHardwareAsset";
            this.lblHardwareAsset.Size = new System.Drawing.Size(100, 17);
            this.lblHardwareAsset.TabIndex = 2;
            this.lblHardwareAsset.Text = "Hardware Asset";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(272, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(276, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "Link Hardware and Software Assets";
            // 
            // navMenu1
            // 
            this.navMenu1.Dock = System.Windows.Forms.DockStyle.Left;
            this.navMenu1.ForeColor = System.Drawing.Color.SlateBlue;
            this.navMenu1.Location = new System.Drawing.Point(0, 0);
            this.navMenu1.Name = "navMenu1";
            this.navMenu1.Size = new System.Drawing.Size(200, 646);
            this.navMenu1.TabIndex = 3;
            // 
            // LinkAssets
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 646);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.navMenu1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "LinkAssets";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Link Assets";
            this.Load += new System.EventHandler(this.LinkAssets_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssetsLinked)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbHardwareAssets;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblSoftwareAsset;
        private System.Windows.Forms.ComboBox cmbSoftwareAssets;
        private System.Windows.Forms.Label lblHardwareAsset;
        private System.Windows.Forms.DataGridView dgvAssetsLinked;
        private System.Windows.Forms.Button btnLinkAssets;
        private System.Windows.Forms.Label label2;
        private NavMenu navMenu1;
        private System.Windows.Forms.Button btnRefresh;
    }
}