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
    public partial class ctrSecheduledTest : UserControl
    {


        private clsManageTestType.enTestType _TestTypeID = clsManageTestType.enTestType.VisionTest;
        

        private clsTestAppointment _TestAppointment;
        public int TestAppointmentID = -1;

        private clsTests _Tests;
        public int TestID = -1;



        public clsManageTestType.enTestType TestTypeID
        {
            get { return _TestTypeID; }


            set
            {
                _TestTypeID = value;

                switch(_TestTypeID)
                {
                    case clsManageTestType.enTestType.VisionTest:
                        {
                            gpbScheduled.Text = "Vision Test";
                            pictureBox1.Image = Resources.Schedule_Vision_Test;
                            break;
                        }
                    case clsManageTestType.enTestType.WrittenTest:
                        {
                            gpbScheduled.Text = "Written Test";
                            pictureBox1.Image = Resources.Schedule_Written_Test;
                            break;
                        }
                    case clsManageTestType.enTestType.StreetTest:
                        {
                            gpbScheduled.Text = "Street Test";
                            pictureBox1.Image = Resources.Schedule_Street_Test;
                            break;
                        }
                    default:
                        {
                            gpbScheduled.Text = "Test Type";
                            pictureBox1.Image = Resources.Test_Type;
                            break;
                        }
                }
            }
        }


        public void LoadInfo( int TestAppointmentId)
        {
            TestAppointmentID = TestAppointmentId;
           _TestAppointment = clsTestAppointment.Find(TestAppointmentId);

            if (_TestAppointment == null)
            {
                MessageBox.Show("Error : No Local Driving License Application ID " + TestAppointmentID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               
                return;
            }


            lblDLAppID.Text = _TestAppointment.LocalDrivingLicenseApplicationID.ToString();
            lblDClass.Text = _TestAppointment.LocalDrivingLicenseApplicationInfo.LicesneClassInfo.ClassName;
            lblName.Text = _TestAppointment.LocalDrivingLicenseApplicationInfo.ApplicationFullName;

            lblTrial.Text =  _TestAppointment.LocalDrivingLicenseApplicationInfo.TotalTrialsPerTest(_TestTypeID).ToString();

            lblFees.Text = _TestAppointment.PaidFees.ToString();
            lblTestID.Text = _TestAppointment.TestID.ToString();
            lblDate.Text = _TestAppointment.AppointmentDate.ToString();


            TestID = _TestAppointment.GetTestID();



        }




        public ctrSecheduledTest()
        {
            InitializeComponent();
        }
























        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
