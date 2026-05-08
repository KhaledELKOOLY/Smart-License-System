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
    public partial class frmListDrivers : Form
    {
        private DataTable _dtDrving;


        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;
            _dtDrving = clsDriver.GetAllDrivers();
            dgvManageDrivers.DataSource = _dtDrving;
            lblRecords.Text = dgvManageDrivers.Rows.Count.ToString();

            if(dgvManageDrivers.Rows.Count > 0)
            {
                dgvManageDrivers.Columns[0].HeaderText = "Driver ID";
                dgvManageDrivers.Columns[0].Width = 80;

                dgvManageDrivers.Columns[1].HeaderText = "Person ID";
                dgvManageDrivers.Columns[1].Width = 80;

                dgvManageDrivers.Columns[2].HeaderText = "National No";
                dgvManageDrivers.Columns[2].Width = 120;

                dgvManageDrivers.Columns[3].HeaderText = "Full Name";
                dgvManageDrivers.Columns[3].Width = 200;

                dgvManageDrivers.Columns[4].HeaderText = "Date";
                dgvManageDrivers.Columns[4].Width = 150;

                dgvManageDrivers.Columns[5].HeaderText = "Active License";
                dgvManageDrivers.Columns[5].Width = 100;

            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterBy = "";

            switch(cbFilter.Text)
            {
                case "Driver ID":
                    FilterBy = "DriverID";
                    break;
                case "Person ID":
                    FilterBy = "PersonID";
                    break;
                case "National No":
                    FilterBy = "NationalNo";
                    break;
                case "Full Name":
                    FilterBy = "FullName";
                    break;
                default:
                    FilterBy = "None";
                    break;
            }

            if(txtFilter.Text.Trim() == "" || FilterBy == "None")
            {
                _dtDrving.DefaultView.RowFilter = "";
                lblRecords.Text = dgvManageDrivers.Rows.Count.ToString();
                return;
            }


            if(FilterBy == "DriverID")
            {
                _dtDrving.DefaultView.RowFilter = string.Format("[{0}] = '{1}'", FilterBy, txtFilter.Text.Trim());

            }
            else if(FilterBy == "PersonID")
            {
                _dtDrving.DefaultView.RowFilter = string.Format("[{0}] = '{1}'", FilterBy, txtFilter.Text.Trim());
            }
            else
            {
                _dtDrving.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterBy, txtFilter.Text.Trim());
            }

            lblRecords.Text = dgvManageDrivers.Rows.Count.ToString();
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
            this.Close();
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
          
            frmShowPersonDetils frm = new frmShowPersonDetils((int)dgvManageDrivers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory((int)dgvManageDrivers.CurrentRow.Cells[1].Value);

            frm.ShowDialog();
        }
    }
}
