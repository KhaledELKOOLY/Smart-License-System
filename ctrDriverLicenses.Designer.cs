namespace Smart_License_System
{
    partial class ctrDriverLicenses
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
            this.components = new System.ComponentModel.Container();
            this.gbDriverLicenses = new System.Windows.Forms.GroupBox();
            this.tbDriverLicense = new System.Windows.Forms.TabControl();
            this.tbLocal = new System.Windows.Forms.TabPage();
            this.dgvLocal = new System.Windows.Forms.DataGridView();
            this.tbInterational = new System.Windows.Forms.TabPage();
            this.dgvInternational = new System.Windows.Forms.DataGridView();
            this.cmsLocalLicenseHistory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsInterenationalLicenseHistory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.sToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gbDriverLicenses.SuspendLayout();
            this.tbDriverLicense.SuspendLayout();
            this.tbLocal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocal)).BeginInit();
            this.tbInterational.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternational)).BeginInit();
            this.cmsLocalLicenseHistory.SuspendLayout();
            this.cmsInterenationalLicenseHistory.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbDriverLicenses
            // 
            this.gbDriverLicenses.BackColor = System.Drawing.Color.White;
            this.gbDriverLicenses.Controls.Add(this.tbDriverLicense);
            this.gbDriverLicenses.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDriverLicenses.Location = new System.Drawing.Point(3, 3);
            this.gbDriverLicenses.Name = "gbDriverLicenses";
            this.gbDriverLicenses.Size = new System.Drawing.Size(763, 235);
            this.gbDriverLicenses.TabIndex = 0;
            this.gbDriverLicenses.TabStop = false;
            this.gbDriverLicenses.Text = "Driver Licenses";
            // 
            // tbDriverLicense
            // 
            this.tbDriverLicense.Controls.Add(this.tbLocal);
            this.tbDriverLicense.Controls.Add(this.tbInterational);
            this.tbDriverLicense.Location = new System.Drawing.Point(6, 20);
            this.tbDriverLicense.Name = "tbDriverLicense";
            this.tbDriverLicense.SelectedIndex = 0;
            this.tbDriverLicense.Size = new System.Drawing.Size(751, 213);
            this.tbDriverLicense.TabIndex = 0;
            // 
            // tbLocal
            // 
            this.tbLocal.Controls.Add(this.dgvLocal);
            this.tbLocal.Location = new System.Drawing.Point(4, 24);
            this.tbLocal.Name = "tbLocal";
            this.tbLocal.Padding = new System.Windows.Forms.Padding(3);
            this.tbLocal.Size = new System.Drawing.Size(743, 185);
            this.tbLocal.TabIndex = 0;
            this.tbLocal.Text = "Local";
            this.tbLocal.UseVisualStyleBackColor = true;
            // 
            // dgvLocal
            // 
            this.dgvLocal.BackgroundColor = System.Drawing.Color.White;
            this.dgvLocal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLocal.Location = new System.Drawing.Point(3, 3);
            this.dgvLocal.Name = "dgvLocal";
            this.dgvLocal.Size = new System.Drawing.Size(737, 179);
            this.dgvLocal.TabIndex = 0;
            // 
            // tbInterational
            // 
            this.tbInterational.Controls.Add(this.dgvInternational);
            this.tbInterational.Location = new System.Drawing.Point(4, 24);
            this.tbInterational.Name = "tbInterational";
            this.tbInterational.Padding = new System.Windows.Forms.Padding(3);
            this.tbInterational.Size = new System.Drawing.Size(743, 185);
            this.tbInterational.TabIndex = 1;
            this.tbInterational.Text = "International";
            this.tbInterational.UseVisualStyleBackColor = true;
            // 
            // dgvInternational
            // 
            this.dgvInternational.BackgroundColor = System.Drawing.Color.White;
            this.dgvInternational.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInternational.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInternational.Location = new System.Drawing.Point(3, 3);
            this.dgvInternational.Name = "dgvInternational";
            this.dgvInternational.Size = new System.Drawing.Size(737, 179);
            this.dgvInternational.TabIndex = 0;
            // 
            // cmsLocalLicenseHistory
            // 
            this.cmsLocalLicenseHistory.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.cmsLocalLicenseHistory.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showToolStripMenuItem});
            this.cmsLocalLicenseHistory.Name = "cmsLocalLicenseHistory";
            this.cmsLocalLicenseHistory.Size = new System.Drawing.Size(184, 40);
            // 
            // showToolStripMenuItem
            // 
            this.showToolStripMenuItem.Image = global::Smart_License_System.Properties.Resources.Show_License;
            this.showToolStripMenuItem.Name = "showToolStripMenuItem";
            this.showToolStripMenuItem.Size = new System.Drawing.Size(183, 36);
            this.showToolStripMenuItem.Text = "Show License Info";
            this.showToolStripMenuItem.Click += new System.EventHandler(this.showToolStripMenuItem_Click);
            // 
            // cmsInterenationalLicenseHistory
            // 
            this.cmsInterenationalLicenseHistory.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.cmsInterenationalLicenseHistory.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sToolStripMenuItem});
            this.cmsInterenationalLicenseHistory.Name = "cmsInterenationalLicenseHistory";
            this.cmsInterenationalLicenseHistory.Size = new System.Drawing.Size(233, 40);
            // 
            // sToolStripMenuItem
            // 
            this.sToolStripMenuItem.Image = global::Smart_License_System.Properties.Resources.International_License_Application;
            this.sToolStripMenuItem.Name = "sToolStripMenuItem";
            this.sToolStripMenuItem.Size = new System.Drawing.Size(232, 36);
            this.sToolStripMenuItem.Text = "Show Interenationa License";
            // 
            // ctrDriverLicenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gbDriverLicenses);
            this.Name = "ctrDriverLicenses";
            this.Size = new System.Drawing.Size(769, 236);
            this.Load += new System.EventHandler(this.ctrDriverLicenses_Load);
            this.gbDriverLicenses.ResumeLayout(false);
            this.tbDriverLicense.ResumeLayout(false);
            this.tbLocal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocal)).EndInit();
            this.tbInterational.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternational)).EndInit();
            this.cmsLocalLicenseHistory.ResumeLayout(false);
            this.cmsInterenationalLicenseHistory.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbDriverLicenses;
        private System.Windows.Forms.TabControl tbDriverLicense;
        private System.Windows.Forms.TabPage tbLocal;
        private System.Windows.Forms.TabPage tbInterational;
        private System.Windows.Forms.DataGridView dgvLocal;
        private System.Windows.Forms.DataGridView dgvInternational;
        private System.Windows.Forms.ContextMenuStrip cmsLocalLicenseHistory;
        private System.Windows.Forms.ToolStripMenuItem showToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsInterenationalLicenseHistory;
        private System.Windows.Forms.ToolStripMenuItem sToolStripMenuItem;
    }
}
