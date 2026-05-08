using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clsDVDLBusiness;

namespace Smart_License_System
{
    public partial class frmListManageApplicationType : Form
    {
        private static DataTable _dtApplicationType;


        public frmListManageApplicationType()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListManageApplicationType_Load(object sender, EventArgs e)
        {
            _dtApplicationType = clsApplicationType.GetAllAplicationType();
            dgvListApplictionType.DataSource = _dtApplicationType;
            lblRecord.Text = dgvListApplictionType.Rows.Count.ToString();


            if(dgvListApplictionType.Rows.Count > 0)
            {
                dgvListApplictionType.Columns[0].HeaderText = "ApplicationTypeID";
                dgvListApplictionType.Columns[0].Width = 110;

                dgvListApplictionType.Columns[1].HeaderText = "ApplicationTypeTitle";
                dgvListApplictionType.Columns[1].Width = 350;

                dgvListApplictionType.Columns[2].HeaderText = "ApplicationFees";
                dgvListApplictionType.Columns[2].Width = 110;
            }


        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateApplicationType frm = new frmUpdateApplicationType((int)dgvListApplictionType.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListManageApplicationType_Load(null, null);
            //dgvListApplictionType.DataSource = clsApplicationType.GetAllAplicationType();
        }
    }
}
