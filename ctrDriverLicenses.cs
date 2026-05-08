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
    public partial class ctrDriverLicenses : UserControl
    {
        private int _DriverID;
        private clsDriver _Driver;
        private DataTable _dtDriverLocalLicenseHistory;
        private DataTable _dtDriverInterenationalLicenseHistory;


        private void _LoadDriverLocalLicenseInfo()
        {
            _dtDriverLocalLicenseHistory = clsDriver.GetLicenses(_DriverID);
            dgvLocal.DataSource = _dtDriverLocalLicenseHistory;

            if(dgvLocal.Rows.Count > 0)
            {
                dgvLocal.Columns[0].HeaderText = "Lic.ID";
                dgvLocal.Columns[0].Width = 100;

                dgvLocal.Columns[1].HeaderText = "App.ID";
                dgvLocal.Columns[1].Width = 100;

                dgvLocal.Columns[2].HeaderText = "Class Name";
                dgvLocal.Columns[2].Width = 150;

                dgvLocal.Columns[3].HeaderText = "Issue Date";
                dgvLocal.Columns[3].Width = 150;

                dgvLocal.Columns[4].HeaderText = "Expiration Date";
                dgvLocal.Columns[4].Width = 150;

                dgvLocal.Columns[5].HeaderText = "Is Active";
                dgvLocal.Columns[5].Width = 80;
            }
        }

        private void _LoadInternationaLicenseInfo()
        {
            _dtDriverInterenationalLicenseHistory = clsDriver.GetInternationaLicenses(_DriverID);
            dgvInternational.DataSource = _dtDriverInterenationalLicenseHistory;

            if(dgvInternational.Rows.Count > 0)
            {
                dgvInternational.Columns[0].HeaderText = "Int.Lic.ID";
                dgvInternational.Columns[0].Width = 100;

                dgvInternational.Columns[1].HeaderText = "Application ID";
                dgvInternational.Columns[1].Width = 100;

                dgvInternational.Columns[2].HeaderText = "L.License.ID";
                dgvInternational.Columns[2].Width = 100;

                dgvInternational.Columns[3].HeaderText = "Issue Date";
                dgvInternational.Columns[3].Width = 150;

                dgvInternational.Columns[4].HeaderText = "Expiration Date";
                dgvInternational.Columns[4].Width = 150;

                dgvInternational.Columns[5].HeaderText = "Is Active";
                dgvInternational.Columns[5].Width = 80;
            }
        }


        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;
            _Driver = clsDriver.FindDriverID(DriverID);

            _LoadDriverLocalLicenseInfo();
            _LoadInternationaLicenseInfo();
        }


        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver = clsDriver.FindPersonID(PersonID);

            if(_Driver == null)
            {
                MessageBox.Show("There is no driver with person linked id = " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _DriverID = _Driver.DriverID;

            _LoadDriverLocalLicenseInfo();
            _LoadInternationaLicenseInfo();
        }

        public void Clear()
        {
            _dtDriverLocalLicenseHistory.Clear();
            _dtDriverInterenationalLicenseHistory.Clear();
        }


        public ctrDriverLicenses()
        {
            InitializeComponent();
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvLocal.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void ctrDriverLicenses_Load(object sender, EventArgs e)
        {

        }
    }
}
