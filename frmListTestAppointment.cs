using clsDVDLBusiness;
using Smart_License_System.Properties;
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
    public partial class frmListTestAppointment : Form
    {

        private DataTable _dtLicenseTestAppointment;
        private int _LocalDrvingLicenseApplicationID;
        private clsManageTestType.enTestType _TestTypeID = clsManageTestType.enTestType.VisionTest;


        public frmListTestAppointment(int LocalDrvingLicenseApplicationID, clsManageTestType.enTestType TestTypeID)
        {
            InitializeComponent();
            _LocalDrvingLicenseApplicationID = LocalDrvingLicenseApplicationID;
            _TestTypeID = TestTypeID; 
        }

        private void _LoadTestTypeImageAndTitle()
        {
            switch(_TestTypeID)
            {
                case clsManageTestType.enTestType.VisionTest:
                    {
                        lblTitel.Text = "Vision Test Appointment";
                        pictureBox1.Image = Resources.Schedule_Vision_Test;
                        break;
                    }
                case clsManageTestType.enTestType.WrittenTest:
                    {
                        lblTitel.Text = "Written Test Appointment";
                        pictureBox1.Image = Resources.Schedule_Written_Test;
                        break;
                    }
                case clsManageTestType.enTestType.StreetTest:
                    {
                        lblTitel.Text = "Street Test Appointment";
                        pictureBox1.Image = Resources.Schedule_Street_Test;
                        break;
                    }
            }
        }

        private void frmListTestAppointment_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImageAndTitle();
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LocalDrvingLicenseApplicationID);
            _dtLicenseTestAppointment = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrvingLicenseApplicationID, (int)_TestTypeID);

            dgvScheduleTest.DataSource = _dtLicenseTestAppointment;
            lblRecords.Text = dgvScheduleTest.Rows.Count.ToString();

            if(dgvScheduleTest.Rows.Count > 0)
            {
                dgvScheduleTest.Columns[0].HeaderText = "Appointment ID";
                dgvScheduleTest.Columns[0].Width = 110;

                dgvScheduleTest.Columns[1].HeaderText = "Appointment Date";
                dgvScheduleTest.Columns[1].Width = 200;

                dgvScheduleTest.Columns[2].HeaderText = "Paid Fees";
                dgvScheduleTest.Columns[2].Width = 100;

                dgvScheduleTest.Columns[3].HeaderText = "Is Locked";
                dgvScheduleTest.Columns[3].Width = 100;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplication(_LocalDrvingLicenseApplicationID);

            if (LocalDrivingLicenseApplication.IsThereAnActiveScheduledTest(_TestTypeID))
            {
                MessageBox.Show("Person Already have an active appointment for this test, You cannot book another one at this time.", "information ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            clsTests ListTest = LocalDrivingLicenseApplication.GetLastTestPerTestType(_TestTypeID);

            if(ListTest == null)
            {
                frmScheduleTest frm = new frmScheduleTest(_LocalDrvingLicenseApplicationID, _TestTypeID);
                frm.ShowDialog();
                frmListTestAppointment_Load(null, null);
                return;


            }

            if(ListTest.TestResult == true)
            {
                MessageBox.Show("This Person already passed this test before , you can only view the result", "information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmScheduleTest frm2 = new frmScheduleTest(ListTest.TestAppointmentInfo.LocalDrivingLicenseApplicationID, _TestTypeID);
            frm2.ShowDialog();
            frmListTestAppointment_Load(null, null);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvScheduleTest.CurrentRow.Cells[0].Value;

            frmScheduleTest frm = new frmScheduleTest(_LocalDrvingLicenseApplicationID, _TestTypeID, TestAppointmentID);
            frm.ShowDialog();
            frmListTestAppointment_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvScheduleTest.CurrentRow.Cells[0].Value;
            Form frm = new frmTakeTest(TestAppointmentID,_TestTypeID);
            frm.ShowDialog();

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
