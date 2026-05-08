namespace Smart_License_System
{
    partial class ctrDriverLicenseInfoWithFilter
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
            this.ctrDrivingLicenseInfo1 = new Smart_License_System.ctrDrivingLicenseInfo();
            this.gbInfoWithFilter = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.gbInfoWithFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctrDrivingLicenseInfo1
            // 
            this.ctrDrivingLicenseInfo1.Location = new System.Drawing.Point(3, 144);
            this.ctrDrivingLicenseInfo1.Name = "ctrDrivingLicenseInfo1";
            this.ctrDrivingLicenseInfo1.Size = new System.Drawing.Size(642, 293);
            this.ctrDrivingLicenseInfo1.TabIndex = 0;
            // 
            // gbInfoWithFilter
            // 
            this.gbInfoWithFilter.Controls.Add(this.btnFilter);
            this.gbInfoWithFilter.Controls.Add(this.txtFilter);
            this.gbInfoWithFilter.Controls.Add(this.label1);
            this.gbInfoWithFilter.Location = new System.Drawing.Point(3, 15);
            this.gbInfoWithFilter.Name = "gbInfoWithFilter";
            this.gbInfoWithFilter.Size = new System.Drawing.Size(642, 123);
            this.gbInfoWithFilter.TabIndex = 1;
            this.gbInfoWithFilter.TabStop = false;
            this.gbInfoWithFilter.Text = "Filter";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(29, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "License ID : ";
            // 
            // txtFilter
            // 
            this.txtFilter.Location = new System.Drawing.Point(124, 49);
            this.txtFilter.Multiline = true;
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(181, 25);
            this.txtFilter.TabIndex = 1;
            this.txtFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            // 
            // btnFilter
            // 
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilter.Location = new System.Drawing.Point(335, 42);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(81, 34);
            this.btnFilter.TabIndex = 2;
            this.btnFilter.Text = "onclick";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // ctrDriverLicenseInfoWithFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gbInfoWithFilter);
            this.Controls.Add(this.ctrDrivingLicenseInfo1);
            this.Name = "ctrDriverLicenseInfoWithFilter";
            this.Size = new System.Drawing.Size(651, 440);
            this.Load += new System.EventHandler(this.ctrDriverLicenseInfoWithFilter_Load);
            this.gbInfoWithFilter.ResumeLayout(false);
            this.gbInfoWithFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ctrDrivingLicenseInfo ctrDrivingLicenseInfo1;
        private System.Windows.Forms.GroupBox gbInfoWithFilter;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Label label1;
    }
}
