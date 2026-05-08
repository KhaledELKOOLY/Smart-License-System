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
    public partial class frmListDetaineLicenses : Form
    {
        private DataTable _dtDetain;
        public frmListDetaineLicenses()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string textFilter = "";

            switch(cmFilter.Text)
            {
                case "Detain ID":
                    textFilter = "DetainID";
                    break;
                case "Is Released":
                    textFilter = "IsReleased";
                    break;
                case "National No.":
                    textFilter = "NationalNo";
                    break;
                case "Full Name":
                    textFilter = "FullName";
                    break;
                case "Release Application ID":
                    textFilter = "ReleaseApplicationID";
                    break;
                default:
                    textFilter = "None";
                    break;

            }


            if(txtFilter.Text.Trim() == "" || textFilter == "None")
            {
                _dtDetain.DefaultView.RowFilter = "";
                lblRecords.Text = dgvDetainLicenses.Rows.Count.ToString();
            }

            if(textFilter == "DetainID")
            {
                _dtDetain.DefaultView.RowFilter = string.Format("[{0}] = {1}", textFilter, txtFilter.Text.Trim());
            }
            else
            {
                _dtDetain.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", textFilter, txtFilter.Text.Trim());
            }

            lblRecords.Text = dgvDetainLicenses.Rows.Count.ToString();
        }

        private void cmFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (txtFilter.Text != "None");

            if(txtFilter.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }
        }

        private void frmListDetaineLicenses_Load(object sender, EventArgs e)
        {
            cmFilter.SelectedIndex = 0;

            _dtDetain = clsDetainedLicense.GetAllDetainedLicense();
            dgvDetainLicenses.DataSource = _dtDetain;
            lblRecords.Text = dgvDetainLicenses.Rows.Count.ToString();

            if (dgvDetainLicenses.Rows.Count > 0)
            {
                dgvDetainLicenses.Columns[0].HeaderText = "D.ID";
                dgvDetainLicenses.Columns[0].Width = 80;

                dgvDetainLicenses.Columns[1].HeaderText = "L.ID";
                dgvDetainLicenses.Columns[1].Width = 80;

                dgvDetainLicenses.Columns[2].HeaderText = "D.Date";
                dgvDetainLicenses.Columns[2].Width = 150;

                dgvDetainLicenses.Columns[3].HeaderText = "Is Released";
                dgvDetainLicenses.Columns[3].Width = 80;

                dgvDetainLicenses.Columns[4].HeaderText = "Fine Fees";
                dgvDetainLicenses.Columns[4].Width = 80;

                dgvDetainLicenses.Columns[5].HeaderText = "Release Date";
                dgvDetainLicenses.Columns[5].Width = 150;

                dgvDetainLicenses.Columns[6].HeaderText = "N.No";
                dgvDetainLicenses.Columns[6].Width = 80;

                dgvDetainLicenses.Columns[7].HeaderText = "Full Name";
                dgvDetainLicenses.Columns[7].Width = 180;

                dgvDetainLicenses.Columns[8].HeaderText = "Release App.ID";
                dgvDetainLicenses.Columns[8].Width = 80;
            }
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonDetils frm = new frmShowPersonDetils((int)dgvDetainLicenses.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void showLicenseDetainsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm2 = new frmShowLicenseInfo((int)dgvDetainLicenses.CurrentRow.Cells[1].Value);
            frm2.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory frm3 = new frmShowPersonLicenseHistory();
            frm3.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainLicenseApplication frm4 = new frmReleaseDetainLicenseApplication();
            frm4.ShowDialog();
        }

        private void cmsDetainLicenses_Opening(object sender, CancelEventArgs e)
        {
            releaseDetainedLicenseToolStripMenuItem.Enabled = !(bool)dgvDetainLicenses.CurrentRow.Cells[3].Value;
        }
    }
}
