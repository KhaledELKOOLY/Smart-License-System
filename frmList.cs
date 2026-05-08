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
    public partial class frmList : Form
    {

        frmUserName _frmusername;
        public frmList(frmUserName frm)
        {
            InitializeComponent();
            _frmusername = frm;
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManagePeople frm = new frmManagePeople();
            frm.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListUser frm2 = new frmListUser();
            frm2.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm3 = new frmUserInfo(clsGlobal.CurretnUser.UserID);
            frm3.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm4 = new frmChangePassword(clsGlobal.CurretnUser.UserID);
            frm4.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurretnUser = null;
            _frmusername.Show();
            this.Close();
        }

        private void signOutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            clsGlobal.CurretnUser = null;
            _frmusername.Show();
            this.Close();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListManageApplicationType frm6 = new frmListManageApplicationType();
            frm6.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestType frm7 = new frmListTestType();
            frm7.ShowDialog();
        }

        private void localLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicenseApplication frm8 = new frmNewLocalDrivingLicenseApplication();
            frm8.ShowDialog();
        }

        private void localDrivingLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplication frm = new frmListLocalDrivingLicenseApplication();    
            frm.ShowDialog();
        }

        private void reToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplication frm2 = new frmListLocalDrivingLicenseApplication();
            frm2.ShowDialog();
        }

        private void renToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicense frm3 = new frmRenewLocalDrivingLicense();
            frm3.ShowDialog();
        }

        private void replToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplacementForDamagedLicense frm4 = new frmReplacementForDamagedLicense();
            frm4.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers frm5 = new frmListDrivers();
            frm5.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm6 = new frmDetainLicenseApplication();
            frm6.ShowDialog();
        }

        private void releaseDetinedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainLicenseApplication frm7 = new frmReleaseDetainLicenseApplication();
            frm7.ShowDialog();
        }

        private void manageDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetaineLicenses frm8 = new frmListDetaineLicenses();
            frm8.ShowDialog();
        }

        private void internationalLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm9 = new frmNewInternationalLicenseApplication();
            frm9.ShowDialog();
        }

        private void internationalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListInternationalLicenseApplications frm1 = new frmListInternationalLicenseApplications();
            frm1.ShowDialog();
        }
    }
}
