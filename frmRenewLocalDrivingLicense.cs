using clsDVDLBusiness;
using Microsoft.Win32;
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
    public partial class frmRenewLocalDrivingLicense : Form
    {
        private int _NewLicenseID = -1;

        public frmRenewLocalDrivingLicense()
        {
            InitializeComponent();
        }

        private void frmRenewLocalDrivingLicense_Load(object sender, EventArgs e)
        {
            ctrDriverLicenseInfoWithFilter1.txtLicneseIDFocus();

            lblApplicationDate.Text = DateTime.Now.ToString();
            lblIssueDate.Text = lblApplicationDate.Text;


            lblExpirationDate.Text = "[????]";
            lblApplicationFees.Text = clsApplicationType.FindApplicationType((int)clsApplication.enApplicationType.RenewDrivingLicense).ApplicationFees.ToString();
            lblCreatedBy.Text = clsGlobal.CurretnUser.UserName;
        }

        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lblOldLicenseID.Text = SelectedLicenseID.ToString();

            likShowLicensesHislory.Enabled = (SelectedLicenseID != -1);

            if(SelectedLicenseID == -1)
            {
                return;
            }

            int DefaultValidityLegth = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.LicenseClassInfor.DefaultValidityLength;
            lblExpirationDate.Text = DateTime.Now.AddYears(DefaultValidityLegth).ToString();
            lblLicenseFees.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.LicenseClassInfor.ClassFees.ToString();
            lblTotalFees.Text = (Convert.ToDecimal(lblApplicationFees.Text) + Convert.ToDecimal(lblLicenseFees.Text)).ToString();
            txtNotes.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.Notes;


            if(!ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.IsLicenseExist())
            {
                MessageBox.Show("Selected License is not yet expired, it will expire on ", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }

            if(!ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not active, choose another license", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }


            btnRenew.Enabled = true;
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to renew this license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            clsLicense NewLicense = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.RenewLicense(txtNotes.Text, clsGlobal.CurretnUser.UserID);

            if(NewLicense == null)
            {
                MessageBox.Show("failed to renew license", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblRenewLocalLicenseApplication.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lblRenewedLiceneID.Text = _NewLicenseID.ToString();
            MessageBox.Show("License Renewed Successfully with id = " + _NewLicenseID.ToString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRenew.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            likShowNewLicensesInfo.Enabled = true;
        }

        private void likShowNewLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }
    }
}
