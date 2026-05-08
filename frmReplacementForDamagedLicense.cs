using clsDVDLBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_License_System
{
    public partial class frmReplacementForDamagedLicense : Form
    {
        private int _NewLicenseID = -1;
        public frmReplacementForDamagedLicense()
        {
            InitializeComponent();
        }

        private int _GetApplicationTypeID()
        {
            if(rdDamagedLicense.Checked)
            {
                return (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense;
            }
            else
            {
                return (int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;
            }
        }

        private clsLicense.enIssueReason _GetIssueReason()
        {
            if(rdDamagedLicense.Checked)
            {
                return clsLicense.enIssueReason.DamagedReplacement;
            }
            else
            {
                return clsLicense.enIssueReason.LostReqlacement;
            }
        }

        private void frmReplacementForDamagedLicense_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = DateTime.Now.ToString();
            lblCreatedByUser.Text = clsGlobal.CurretnUser.UserName; 
            rdDamagedLicense.Checked = true;
        }

        private void rdDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement for Damaged License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.FindApplicationType(_GetApplicationTypeID()).ApplicationFees.ToString();
        }

        private void rdLostLicese_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement for Lost License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.FindApplicationType(_GetApplicationTypeID()).ApplicationFees.ToString();
        }

        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int NewLicenseID = obj;

            lblOldLicenseID.Text = NewLicenseID.ToString();
            likShowLicenseHistory.Enabled = (NewLicenseID != -1);

            if(NewLicenseID == -1)
            {
                return;
            }

            if(!ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not active, choose another license", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplacement.Enabled = false;
                return;
            }

            btnIssueReplacement.Enabled = true;
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to issue replacement for this license?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.Replace(_GetIssueReason(), clsGlobal.CurretnUser.UserID);


            if(NewLicense == null)
            {
                MessageBox.Show("Faild to issue replacement license", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblLocalReplacementApplicationID.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lblReplacedLicenseID.Text = NewLicense.ToString();
            MessageBox.Show("Licensed replaced Successfully with id = " + _NewLicenseID.ToString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssueReplacement.Enabled = false;
            gbRepalcementFor.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            likShowNewLicenseInfo.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void likShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm2 = new frmShowLicenseInfo(_NewLicenseID);
            frm2.ShowDialog();
        }
    }
}
