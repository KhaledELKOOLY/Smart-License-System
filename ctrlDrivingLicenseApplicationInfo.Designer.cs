namespace Smart_License_System
{
    partial class ctrlDrivingLicenseApplicationInfo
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
            this.grpDrivingLicenseApplicationInfo = new System.Windows.Forms.GroupBox();
            this.likShowLicenseInfo = new System.Windows.Forms.LinkLabel();
            this.lblPassedTests = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblApplicationForLicense = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblApplicationID = new System.Windows.Forms.Label();
            this.lbl = new System.Windows.Forms.Label();
            this.ctrlApplicationBasicInfo1 = new Smart_License_System.ctrlApplicationBasicInfo();
            this.grpDrivingLicenseApplicationInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpDrivingLicenseApplicationInfo
            // 
            this.grpDrivingLicenseApplicationInfo.Controls.Add(this.likShowLicenseInfo);
            this.grpDrivingLicenseApplicationInfo.Controls.Add(this.lblPassedTests);
            this.grpDrivingLicenseApplicationInfo.Controls.Add(this.label5);
            this.grpDrivingLicenseApplicationInfo.Controls.Add(this.lblApplicationForLicense);
            this.grpDrivingLicenseApplicationInfo.Controls.Add(this.label3);
            this.grpDrivingLicenseApplicationInfo.Controls.Add(this.lblApplicationID);
            this.grpDrivingLicenseApplicationInfo.Controls.Add(this.lbl);
            this.grpDrivingLicenseApplicationInfo.Location = new System.Drawing.Point(3, 14);
            this.grpDrivingLicenseApplicationInfo.Name = "grpDrivingLicenseApplicationInfo";
            this.grpDrivingLicenseApplicationInfo.Size = new System.Drawing.Size(687, 124);
            this.grpDrivingLicenseApplicationInfo.TabIndex = 1;
            this.grpDrivingLicenseApplicationInfo.TabStop = false;
            this.grpDrivingLicenseApplicationInfo.Text = "Driving License Application Info";
            // 
            // likShowLicenseInfo
            // 
            this.likShowLicenseInfo.AutoSize = true;
            this.likShowLicenseInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.likShowLicenseInfo.Location = new System.Drawing.Point(117, 82);
            this.likShowLicenseInfo.Name = "likShowLicenseInfo";
            this.likShowLicenseInfo.Size = new System.Drawing.Size(114, 16);
            this.likShowLicenseInfo.TabIndex = 6;
            this.likShowLicenseInfo.TabStop = true;
            this.likShowLicenseInfo.Text = "Show License Info";
            this.likShowLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.likShowLicenseInfo_LinkClicked);
            // 
            // lblPassedTests
            // 
            this.lblPassedTests.AutoSize = true;
            this.lblPassedTests.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassedTests.Location = new System.Drawing.Point(489, 80);
            this.lblPassedTests.Name = "lblPassedTests";
            this.lblPassedTests.Size = new System.Drawing.Size(14, 16);
            this.lblPassedTests.TabIndex = 5;
            this.lblPassedTests.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(370, 80);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Passed Tests : ";
            // 
            // lblApplicationForLicense
            // 
            this.lblApplicationForLicense.AutoSize = true;
            this.lblApplicationForLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationForLicense.Location = new System.Drawing.Point(476, 41);
            this.lblApplicationForLicense.Name = "lblApplicationForLicense";
            this.lblApplicationForLicense.Size = new System.Drawing.Size(36, 16);
            this.lblApplicationForLicense.TabIndex = 3;
            this.lblApplicationForLicense.Text = "[???]";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(314, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(156, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Application For License : ";
            // 
            // lblApplicationID
            // 
            this.lblApplicationID.AutoSize = true;
            this.lblApplicationID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationID.Location = new System.Drawing.Point(114, 41);
            this.lblApplicationID.Name = "lblApplicationID";
            this.lblApplicationID.Size = new System.Drawing.Size(36, 16);
            this.lblApplicationID.TabIndex = 1;
            this.lblApplicationID.Text = "[???]";
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.Location = new System.Drawing.Point(6, 41);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(90, 16);
            this.lbl.TabIndex = 0;
            this.lbl.Text = "L.D.L.App.ID : ";
            // 
            // ctrlApplicationBasicInfo1
            // 
            this.ctrlApplicationBasicInfo1.Location = new System.Drawing.Point(3, 144);
            this.ctrlApplicationBasicInfo1.Name = "ctrlApplicationBasicInfo1";
            this.ctrlApplicationBasicInfo1.Size = new System.Drawing.Size(687, 254);
            this.ctrlApplicationBasicInfo1.TabIndex = 0;
            // 
            // ctrlDrivingLicenseApplicationInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grpDrivingLicenseApplicationInfo);
            this.Controls.Add(this.ctrlApplicationBasicInfo1);
            this.Name = "ctrlDrivingLicenseApplicationInfo";
            this.Size = new System.Drawing.Size(693, 396);
            this.Load += new System.EventHandler(this.ctrlDrivingLicenseApplicationInfo_Load);
            this.grpDrivingLicenseApplicationInfo.ResumeLayout(false);
            this.grpDrivingLicenseApplicationInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlApplicationBasicInfo ctrlApplicationBasicInfo1;
        private System.Windows.Forms.GroupBox grpDrivingLicenseApplicationInfo;
        private System.Windows.Forms.Label lblPassedTests;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblApplicationForLicense;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblApplicationID;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.LinkLabel likShowLicenseInfo;
    }
}
