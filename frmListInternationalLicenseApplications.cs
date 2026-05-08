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
    public partial class frmListInternationalLicenseApplications : Form
    {

        private DataTable _dtInternationalLicenseApplication;
        public frmListInternationalLicenseApplications()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmListInternationalLicenseApplications_Load(object sender, EventArgs e)
        {
            _dtInternationalLicenseApplication = clsInternationalLicense.GetAllInternationalLicense();
            cbFilter.SelectedIndex = 0;
            dgvInternationalLicenseApplication.DataSource = _dtInternationalLicenseApplication;
            lblRecords.Text = dgvInternationalLicenseApplication.Rows.Count.ToString();

            if(dgvInternationalLicenseApplication.Rows.Count > 0)
            {
                dgvInternationalLicenseApplication.Columns[0].HeaderText = "Int.License ID";
                dgvInternationalLicenseApplication.Columns[0].Width = 80;

                dgvInternationalLicenseApplication.Columns[1].HeaderText = "Application ID";
                dgvInternationalLicenseApplication.Columns[1].Width = 80;

                dgvInternationalLicenseApplication.Columns[2].HeaderText = "Driver ID";
                dgvInternationalLicenseApplication.Columns[2].Width = 80;

                dgvInternationalLicenseApplication.Columns[3].HeaderText = "L.License ID";
                dgvInternationalLicenseApplication.Columns[3].Width = 80;

                dgvInternationalLicenseApplication.Columns[4].HeaderText = "Issue Date";
                dgvInternationalLicenseApplication.Columns[4].Width = 150;

                dgvInternationalLicenseApplication.Columns[5].HeaderText = "Expiration Date";
                dgvInternationalLicenseApplication.Columns[5].Width = 150;

                dgvInternationalLicenseApplication.Columns[6].HeaderText = "Is Active";
                dgvInternationalLicenseApplication.Columns[6].Width = 80;

            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string textFilter = "";

            switch(cbFilter.Text)
            {
                case "International License ID":
                    textFilter = "InternationalLicenseID";
                    break;
                case "Application ID":
                    textFilter = "ApplicationID";
                    break;
                case "Driver ID":
                    textFilter = "DriverID";
                    break;
                case "Local License ID":
                    textFilter = "LocalLicenseID";
                    break;
                case "Is Active":
                    textFilter = "IsActive";
                    break;
                default:
                    textFilter = "None";
                    break;
            }


            if(txtFilter.Text.Trim() == "" || textFilter == "None")
            {
                _dtInternationalLicenseApplication.DefaultView.RowFilter = "";
                lblRecords.Text = dgvInternationalLicenseApplication.Rows.Count.ToString();
                return;
            }

            if(textFilter == "InternationalLicenseID")
            {
                _dtInternationalLicenseApplication.DefaultView.RowFilter = string.Format("[{0}] = {1}", textFilter, txtFilter.Text.Trim());
            }
            else
            {
                _dtInternationalLicenseApplication.DefaultView.RowFilter = string.Format("[{0}] LIKE '%{1}%'", textFilter, txtFilter.Text.Trim());
            }

            lblRecords.Text = dgvInternationalLicenseApplication.Rows.Count.ToString();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilter.Text != "None");

            if(txtFilter.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
                frmListInternationalLicenseApplications_Load(null, null);
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonDetils frm  = new frmShowPersonDetils((int)dgvInternationalLicenseApplication.CurrentRow.Cells[2].Value);
            frm.ShowDialog(); 
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvInternationalLicenseApplication.CurrentRow.Cells[3].Value);
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory((int)dgvInternationalLicenseApplication.CurrentRow.Cells[2].Value);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
