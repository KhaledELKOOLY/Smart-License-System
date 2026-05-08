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
    public partial class frmNewInternationalLicenseApplication : Form
    {
        private int _InternationalLicenseID = -1;

        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
        }

        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;

            lblLocalLicenseID.Text = SelectedLicenseID.ToString();

            likShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            if (SelectedLicenseID == -1)
            {
                return;
            }

            if(ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.LicenseClass != 3)
            {
                MessageBox.Show("Selected License should be classe 3 ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int ActiveInternationalLicenseID = clsInternationalLicense.GetActiveInternationalLicense(SelectedLicenseID);

            if(ActiveInternationalLicenseID != -1)
            {
                MessageBox.Show("Person arleady has an active International License ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                likShowLicensesInfo.Enabled = true;
                _InternationalLicenseID = ActiveInternationalLicenseID;
                btnIssue.Enabled = false;
                return;
            }

                btnIssue.Enabled = true;
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to issue new International License for this person ? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsInternationalLicense InternationalLicense = new clsInternationalLicense();

            InternationalLicense.ApplicantPersonID = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.DriverInfo.PersonID;
            InternationalLicense.ApplicationDate = DateTime.Now;
            InternationalLicense.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            InternationalLicense.LastStatusDate = DateTime.Now;
            InternationalLicense.PaidFees = clsApplicationType.FindApplicationType((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees;
            InternationalLicense.CreatedByByUserID = clsGlobal.CurretnUser.UserID;

            InternationalLicense.DriverID = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.DriverID;
            InternationalLicense.IssuedUsingLocalLicenseID = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.LicenseID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);

            InternationalLicense.CreatedByUserID = clsGlobal.CurretnUser.UserID;

            if(!InternationalLicense.Save())
            {
                MessageBox.Show("Faild to Issue International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            lblILApplicationID.Text = InternationalLicense.ApplicationID.ToString();
            _InternationalLicenseID = InternationalLicense.InternationalLicenseID;
            lblILLicenseID.Text = InternationalLicense.InternationalLicenseID.ToString();
            MessageBox.Show("Internatioal License Issued Successfully with ID= " + InternationalLicense.ToString() ,"Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssue.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            likShowLicensesInfo.Enabled = true;


        }

        private void likShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmInternationaLicenseInfo frm = new frmInternationaLicenseInfo(_InternationalLicenseID);
            frm.ShowDialog();
        }

        private void likShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.LicenseID);
            frm.ShowDialog();
        }
    }
}
