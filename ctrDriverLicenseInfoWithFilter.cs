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
    public partial class ctrDriverLicenseInfoWithFilter : UserControl
    {

        public event Action<int> OnLicenseSelected;

        protected virtual void LicenseSelected(int LicenseID)
        {
            Action<int> handler = OnLicenseSelected;

            if(handler != null)
            {
                handler(LicenseID);
            }
        }


        public ctrDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
        }

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get { return _FilterEnabled; }

            set
            {
                _FilterEnabled = value;
                gbInfoWithFilter.Enabled = _FilterEnabled;
            }
        }

        private int _LicenseID = -1;

        public int LicenseID
        {
            get { return ctrDrivingLicenseInfo1.LicenseID; }
        }
        public clsLicense SelectedLicneseInfo
        {
            get { return ctrDrivingLicenseInfo1.SelectedLicenseInfo; }
        }

        public void LoadLicenseInfo(int LicneseID)
        {
            txtFilter.Text = LicneseID.ToString();
            ctrDrivingLicenseInfo1.LoadInfo(LicneseID);
            _LicenseID = ctrDrivingLicenseInfo1.LicenseID;
            if(OnLicenseSelected != null && FilterEnabled)
            {
                LicenseSelected(_LicenseID);
            }
        }
        private void ctrDriverLicenseInfoWithFilter_Load(object sender, EventArgs e)
        {

        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide , put the mouse over the red info","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFilter.Focus();
                return;
            }

            _LicenseID = int.Parse(txtFilter.Text);
            LoadLicenseInfo(_LicenseID);
        }


        public void txtLicneseIDFocus()
        {
            txtFilter.Focus();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);


            if(e.KeyChar == (char)13)
            {
                btnFilter.PerformClick();
            }
        }
    }
}
