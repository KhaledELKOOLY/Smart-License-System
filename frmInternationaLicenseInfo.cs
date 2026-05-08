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
    public partial class frmInternationaLicenseInfo : Form
    {

        private int _InternationalLicenseID = -1;
        public frmInternationaLicenseInfo(int internationalLicenseID)
        {
            InitializeComponent();
            _InternationalLicenseID = internationalLicenseID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmInternationaLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrInternationalLicenses1.LoadInfo(_InternationalLicenseID);
        }
    }
}
