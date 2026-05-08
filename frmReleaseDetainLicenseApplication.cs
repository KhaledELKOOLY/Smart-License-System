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
    public partial class frmReleaseDetainLicenseApplication : Form
    {
        private int _SelectedLicenseID = -1;

        public frmReleaseDetainLicenseApplication()
        {
            InitializeComponent();
        }
        public frmReleaseDetainLicenseApplication(int SelectedLicenseID)
        {
            InitializeComponent();
            _SelectedLicenseID = SelectedLicenseID;

            ctrDriverLicenseInfoWithFilter1.LoadLicenseInfo(_SelectedLicenseID);
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
        }


        private void frmReleaseDetainLicenseApplication_Load(object sender, EventArgs e)
        {

        }
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_SelectedLicenseID);
            frm.ShowDialog();
        }

        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _SelectedLicenseID = obj;

            lblLicenseID.Text = _SelectedLicenseID.ToString();
    
            likShowLicensesHistory.Enabled = (_SelectedLicenseID != -1);

            if(_SelectedLicenseID == -1)
            {
                return;
            }

            if(!ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.IsActive)
            {
                MessageBox.Show("Selected License i is not detained, choose another one.", "License Release", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            lblApplicationFees.Text = clsApplicationType.FindApplicationType((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicense).ApplicationFees.ToString();
            lblCreatedByUser.Text = clsGlobal.CurretnUser.UserName;

            lblDetainID.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.DetainID.ToString();

            lblLicenseID.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.LicenseID.ToString();
            
            lblCreatedByUser.Text  = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.DetainInfo.CreatedByUserIDInfor.UserID.ToString();
            lblDetainDate.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.DetainInfo.DetainDate.ToString();
            lblFineFees.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.DetainInfo.FineFees.ToString();
            lblTotalFees.Text = (Convert.ToDecimal(lblApplicationFees.Text) + Convert.ToDecimal(lblFineFees.Text)).ToString();

            btnRelease.Enabled = true;

        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to release this license?", "License Release", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                return;
            }

            int ApplicationID = -1;

            bool IsRelease = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.ReleaseDetainedLicense(clsGlobal.CurretnUser.UserID, ref ApplicationID);

            lblApplicationID.Text = ApplicationID.ToString();

            if(!IsRelease)
            {
                MessageBox.Show("Failed to release the license, try again.", "License Release", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Detained license released successfully.", "License Release", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRelease.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            likShowLicensesInfo.Enabled = true;
        }

        private void likShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory  frm = new frmShowPersonLicenseHistory(ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.DetainInfo.ReleasedByUserInfo.PersonID);
            frm.ShowDialog();
        }
    }
}
