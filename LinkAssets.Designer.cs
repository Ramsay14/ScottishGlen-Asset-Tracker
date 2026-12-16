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
            this.header1 = new ScottishGlen_Asset_Tracker.Header();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnLinkAssets = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvAssetsLinked = new System.Windows.Forms.DataGridView();
            this.lblSoftwareAsset = new System.Windows.Forms.Label();
            this.cmbSoftwareAssets = new System.Windows.Forms.ComboBox();
            this.lblHardwareAsset = new System.Windows.Forms.Label();
            this.cmbHardwareAssets = new System.Windows.Forms.ComboBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssetsLinked)).BeginInit();
            this.SuspendLayout();
            // 
            // header1
            // 
            this.header1.BackColor = System.Drawing.Color.White;
            this.header1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.header1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.header1.ForeColor = System.Drawing.Color.White;
            this.header1.Location = new System.Drawing.Point(0, 0);
            this.header1.Name = "header1";
            this.header1.Size = new System.Drawing.Size(1314, 776);
            this.header1.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnRefresh.BackgroundImage")));
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1198, 397);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(28, 28);
            this.btnRefresh.TabIndex = 16;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnLinkAssets
            // 
            this.btnLinkAssets.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnLinkAssets.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLinkAssets.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLinkAssets.ForeColor = System.Drawing.Color.White;
            this.btnLinkAssets.Location = new System.Drawing.Point(1033, 309);
            this.btnLinkAssets.Name = "btnLinkAssets";
            this.btnLinkAssets.Size = new System.Drawing.Size(95, 45);
            this.btnLinkAssets.TabIndex = 15;
            this.btnLinkAssets.Text = "Link Assets";
            this.btnLinkAssets.UseVisualStyleBackColor = false;
            this.btnLinkAssets.Click += new System.EventHandler(this.btnLinkAssets_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(280, 397);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 20);
            this.label2.TabIndex = 14;
            this.label2.Text = "Existing Asset Links";
            // 
            // dgvAssetsLinked
            // 
            this.dgvAssetsLinked.AllowUserToAddRows = false;
            this.dgvAssetsLinked.AllowUserToDeleteRows = false;
            this.dgvAssetsLinked.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAssetsLinked.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAssetsLinked.Location = new System.Drawing.Point(283, 426);
            this.dgvAssetsLinked.MultiSelect = false;
            this.dgvAssetsLinked.Name = "dgvAssetsLinked";
            this.dgvAssetsLinked.ReadOnly = true;
            this.dgvAssetsLinked.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAssetsLinked.Size = new System.Drawing.Size(943, 306);
            this.dgvAssetsLinked.TabIndex = 13;
            // 
            // lblSoftwareAsset
            // 
            this.lblSoftwareAsset.AutoSize = true;
            this.lblSoftwareAsset.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoftwareAsset.Location = new System.Drawing.Point(655, 300);
            this.lblSoftwareAsset.Name = "lblSoftwareAsset";
            this.lblSoftwareAsset.Size = new System.Drawing.Size(107, 20);
            this.lblSoftwareAsset.TabIndex = 12;
            this.lblSoftwareAsset.Text = "Software Asset";
            // 
            // cmbSoftwareAssets
            // 
            this.cmbSoftwareAssets.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSoftwareAssets.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbSoftwareAssets.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSoftwareAssets.FormattingEnabled = true;
            this.cmbSoftwareAssets.Location = new System.Drawing.Point(658, 320);
            this.cmbSoftwareAssets.Name = "cmbSoftwareAssets";
            this.cmbSoftwareAssets.Size = new System.Drawing.Size(327, 25);
            this.cmbSoftwareAssets.TabIndex = 11;
            this.cmbSoftwareAssets.Tag = "";
            // 
            // lblHardwareAsset
            // 
            this.lblHardwareAsset.AutoSize = true;
            this.lblHardwareAsset.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHardwareAsset.Location = new System.Drawing.Point(279, 300);
            this.lblHardwareAsset.Name = "lblHardwareAsset";
            this.lblHardwareAsset.Size = new System.Drawing.Size(113, 20);
            this.lblHardwareAsset.TabIndex = 10;
            this.lblHardwareAsset.Text = "Hardware Asset";
            // 
            // cmbHardwareAssets
            // 
            this.cmbHardwareAssets.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHardwareAssets.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbHardwareAssets.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbHardwareAssets.FormattingEnabled = true;
            this.cmbHardwareAssets.Location = new System.Drawing.Point(282, 320);
            this.cmbHardwareAssets.Name = "cmbHardwareAssets";
            this.cmbHardwareAssets.Size = new System.Drawing.Size(327, 25);
            this.cmbHardwareAssets.TabIndex = 9;
            this.cmbHardwareAssets.Tag = "";
            // 
            // txtDescription
            // 
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription.Location = new System.Drawing.Point(280, 196);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(738, 82);
            this.txtDescription.TabIndex = 29;
            this.txtDescription.Text = "Associate software assets with hardware assets to maintain an accurate record of " +
    "operating systems and their associated devices. Select a hardware and software a" +
    "sset from the boxes below to link them.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(278, 150);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(349, 30);
            this.lblTitle.TabIndex = 28;
            this.lblTitle.Text = "Link Hardware and Software Assets";
            // 
            // LinkAssets
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1314, 776);
            this.ControlBox = false;
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnLinkAssets);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvAssetsLinked);
            this.Controls.Add(this.lblSoftwareAsset);
            this.Controls.Add(this.cmbSoftwareAssets);
            this.Controls.Add(this.lblHardwareAsset);
            this.Controls.Add(this.cmbHardwareAssets);
            this.Controls.Add(this.header1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "LinkAssets";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Link Assets";
            this.Load += new System.EventHandler(this.LinkAssets_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssetsLinked)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Header header1;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnLinkAssets;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvAssetsLinked;
        private System.Windows.Forms.Label lblSoftwareAsset;
        private System.Windows.Forms.ComboBox cmbSoftwareAssets;
        private System.Windows.Forms.Label lblHardwareAsset;
        private System.Windows.Forms.ComboBox cmbHardwareAssets;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblTitle;
    }
}