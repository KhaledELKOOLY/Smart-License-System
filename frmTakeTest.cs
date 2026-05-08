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
    


    public partial class frmTakeTest : Form
    {
        private int _AppointmentID = -1;
        private clsManageTestType.enTestType _TestType;

        private int _TestID = -1;
        private clsTests _Test;



        public frmTakeTest(int AppointmentID, clsManageTestType.enTestType TestType)
        {
            InitializeComponent();
            _AppointmentID = AppointmentID;
            _TestType = TestType;
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrSecheduledTest1.TestTypeID = _TestType;

            ctrSecheduledTest1.LoadInfo(_AppointmentID);

            if (ctrSecheduledTest1.TestAppointmentID == -1)
                btnSave.Enabled = false;
            else
                btnSave.Enabled = true;

            int _TestID = ctrSecheduledTest1.TestID;

            if (_TestID != -1)
            {
                _Test = clsTests.Find(_TestID);

                if (_Test.TestResult)
                    rdPass.Checked = true;
                else
                    rdFail.Checked = true;
                txtNotes.Text = _Test.Notes;
                lblError.Visible = true;
                rdFail.Enabled = false;
                rdPass.Enabled = false;

            }

            else
                _Test = new clsTests();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to save? After that you cannot change", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                return;
            }

            _Test.TestAppointmentID = _AppointmentID;
            _Test.TestResult = rdPass.Checked;
            _Test.Notes = txtNotes.Text.Trim();
            _Test.CreatedByUserID = clsGlobal.CurretnUser.UserID;

            if(_Test.Save())
            {
                MessageBox.Show("Date Saved Successfully.", "Saved",MessageBoxButtons.OK, MessageBoxIcon.Question);
                btnSave.Enabled = false;
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
