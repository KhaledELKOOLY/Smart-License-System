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
    public partial class frmDetainLicenseApplication : Form
    {

        private int _DetainID = -1;
        private int _SelectedLicenseID = -1;

        public frmDetainLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmDetainLicenseApplication_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = string.Format(DateTime.Now.ToString());
            lblCreatedByUser.Text = clsGlobal.CurretnUser.UserName;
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


            if(ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.IsActive)
            {
                MessageBox.Show("Selected License I already active, you can not detain it.", "License Detain", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            txtFineFees.Focus();
            btnDetain.Enabled = true;

        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to detain this license?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
            {
                return;
            }

            _DetainID = ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.Detain(Convert.ToDecimal(txtFineFees.Text.Trim()), Convert.ToInt32(lblCreatedByUser.Text.Trim()));

            if(_DetainID == -1)
            {
                MessageBox.Show("Error occurred while detaining the license, try again.", "License Detain", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDetainID.Text = _DetainID.ToString();

            MessageBox.Show("License Detained Successfully with id = " + _DetainID.ToString(), "License Detain", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnDetain.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            txtFineFees.Enabled = false;
            likShowLicensesInfo.Enabled = true;

        }

        private void likShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_SelectedLicenseID);
            frm.ShowDialog();
        }

        private void likShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrDriverLicenseInfoWithFilter1.SelectedLicneseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }
    }
}
