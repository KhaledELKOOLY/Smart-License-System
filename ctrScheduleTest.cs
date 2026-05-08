using clsDVDLBusiness;
using Smart_License_System.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_License_System
{
    public partial class ctrScheduleTest : UserControl
    {
        private enum enMode { AddNew = 0, Update = 1};
        private enMode _Mode = enMode.AddNew;

        public enum enCreationMode { FirstTimeSchedule = 0, RetakeTestSchedule = 1};
        private enCreationMode _CreationMode = enCreationMode.FirstTimeSchedule;

        private clsManageTestType.enTestType _TestTypeID = clsManageTestType.enTestType.VisionTest;

        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID = -1;

        private clsTestAppointment _TestAppointment;
        private int _TestAppointmentID = -1;


        public clsManageTestType.enTestType TestTypeID
        {
            get { return _TestTypeID; }


            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {
                    case clsManageTestType.enTestType.VisionTest:
                        {
                            gbScheduleTest.Text = "Vision Test";
                            lblScheduleTest.Text = "Vision Test";
                            pictureBox1.Image = Resources.Schedule_Vision_Test; 
                            break;
                        }
                    case clsManageTestType.enTestType.WrittenTest:
                        {
                            gbScheduleTest.Text = "Written Test";
                            lblScheduleTest.Text = "Written Test";
                            pictureBox1.Image = Resources.Schedule_Written_Test;
                            break;
                        }
                    case clsManageTestType.enTestType.StreetTest:
                        {
                            gbScheduleTest.Text = "Street Test";
                            lblScheduleTest.Text = " Street Test";
                            pictureBox1.Image = Resources.Schedule_Street_Test;
                            break;
                        }
                    default:
                        {
                            gbScheduleTest.Text = "Test Type";
                            lblScheduleTest.Text = "Sechedule Test";
                            pictureBox1.Image = Resources.Test_Type;
                            break;
                        }
                }
            }
        }



        public void LoadInfo(int LocalDrivingLicenseApplicationID, int AppointmentID = -1)
        {
            if(AppointmentID == -1)
            {
                _Mode = enMode.AddNew;
            }
            else
            {
                _Mode = enMode.Update;
            }

            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestAppointmentID = AppointmentID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplication(_LocalDrivingLicenseApplicationID);

            if( _LocalDrivingLicenseApplication == null )
            {
                MessageBox.Show("Error : No Local Driving License Application ID " +  _LocalDrivingLicenseApplicationID , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }


            if(_LocalDrivingLicenseApplication.DoseAttendTestType(_TestTypeID))
            {
                _CreationMode = enCreationMode.RetakeTestSchedule;
            }
            else
            {
                _CreationMode = enCreationMode.FirstTimeSchedule;
            }

            if(_CreationMode == enCreationMode.RetakeTestSchedule)
            {
                lblApplicationFees.Text = clsApplicationType.FindApplicationType((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblTotalFees.Text = "Schedule Retake Test";
                lblTestApplication.Text = "0";
            }
            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblTotalFees.Text = "Schedule Test";
                lblTestApplication.Text = "N/A";
                lblApplicationFees.Text = "0";
            }


            lblLocalDrivingLicenseApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblLicenseDrivingClass.Text = _LocalDrivingLicenseApplication.LicesneClassInfo.ClassName;
            lblName.Text = _LocalDrivingLicenseApplication.ApplicationFullName;

            lblTrial.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest(_TestTypeID).ToString(); 

            if(_Mode == enMode.AddNew)
            {
                lblFees.Text = clsManageTestType.FindManageTestType(_TestTypeID).TestTypeFees.ToString();
                dtDate.MinDate = DateTime.Now;
                lblTestApplication.Text = "N/A";

                _TestAppointment = new clsTestAppointment();
            }
            else
            {
                if (!_LoadTestAppointmentData())
                    return;
            }

            lblTotalFees.Text = (Convert.ToSingle(lblFees.Text) + Convert.ToSingle(lblApplicationFees.Text)).ToString();

            if (!_HandleActiveTestAppointmentConstrint())
                return;
            if (!_HandleAppointmentLockedConstraint())
                return;
            if (!_HandlePrviousTestConstrint())
                return;

        }

        private bool _HandlePrviousTestConstrint()
        {
            switch(TestTypeID)
            {
                case clsManageTestType.enTestType.VisionTest:
                    lblError.Visible = false;
                    return true;
                case clsManageTestType.enTestType.WrittenTest:
                    if(!_LocalDrivingLicenseApplication.DosePassTestType(clsManageTestType.enTestType.VisionTest))
                    {
                        lblError.Text = "Cannot Sechule, Vision Test Should be passed First ";
                        lblError.Visible = true;
                        btnSave.Enabled = false;
                        dtDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblError.Visible = false;
                        btnSave.Enabled = true;
                        dtDate.Enabled = true;

                    }
                    return true;

                case clsManageTestType.enTestType.StreetTest:
                    if (!_LocalDrivingLicenseApplication.DosePassTestType(clsManageTestType.enTestType.WrittenTest))
                    {
                        lblError.Text = "Cannot Sechule , Writtent Test should be passed first";
                        lblError.Visible = true;
                        btnSave.Enabled = false;
                        dtDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblError.Visible = false;
                        btnSave.Enabled = true;
                        dtDate.Enabled = true;
                    }
                    return true;
            }
            return true;
        }


        private bool _HandleAppointmentLockedConstraint()
        {
            if (_TestAppointment.IsLocked)
            {
                lblError.Visible = true;
                lblError.Text = "Person already set for the test, appointment locked .";
                dtDate.Enabled = false;
                btnSave.Enabled = false;
                return false;
            }
            else
                lblError.Visible = false;

            return false;


          
        }

        private bool _HandleActiveTestAppointmentConstrint()
        {
            if (_Mode == enMode.AddNew && clsLocalDrivingLicenseApplication.IsThereAnActiveScheduledTest(_LocalDrivingLicenseApplicationID, TestTypeID))
            {
                lblError.Text = "Person Already have an active appointment for this test Appointment";
                btnSave.Enabled = false;
                dtDate.Enabled = false;
                return false;
            }
            return true;
        }

        private bool _LoadTestAppointmentData()
        {
            _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);

            if (_TestAppointment == null)
            {
                MessageBox.Show("Error: No Appointmnet with ID = " + _TestAppointmentID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return false;

            }

            lblFees.Text = _TestAppointment.PaidFees.ToString();

            if (DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate) < 0)
                dtDate.MinDate = DateTime.Now;
            else
                dtDate.MinDate = _TestAppointment.AppointmentDate;

            dtDate.Value = _TestAppointment.AppointmentDate;

            if(_TestAppointment.RetakeTestApplicationID == -1)
            {
                lblApplicationFees.Text = "0";
                lblTestApplication.Text = "N/A";
            }
            else
            {
                lblApplicationFees.Text = _TestAppointment.RetakeTestAppInfo.PaidFees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblScheduleTest.Text = "Schedule Retake Test";
                lblTestApplication.Text = _TestAppointment.RetakeTestApplicationID.ToString();
            }

            return true;
        }



        public ctrScheduleTest()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeApplication())
                return;


            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            _TestAppointment.AppointmentDate = dtDate.Value;
            _TestAppointment.PaidFees = Convert.ToDecimal(lblFees.Text);
            _TestAppointment.CreatedByUserID = clsGlobal.CurretnUser.UserID;

            if(_TestAppointment.Save())
            {
                _Mode = enMode.Update;
                MessageBox.Show("Data Saved Successfully .", "Successfully", MessageBoxButtons.OK, MessageBoxIcon.Question);

            }
            else
            {
                MessageBox.Show("Error: Date ont saved", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private bool _HandleRetakeApplication()
        {
            if(_Mode == enMode.AddNew && _CreationMode == enCreationMode.RetakeTestSchedule)
            {
                clsApplication Application = new clsApplication();

                Application.ApplicantPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RetakeTest;
                Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
                Application.LastStatusDate = DateTime.Now;
                Application.PaidFees = clsApplicationType.FindApplicationType((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees;
                Application.CreatedByByUserID = clsGlobal.CurretnUser.UserID;

                if(!Application.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = -1;

                    MessageBox.Show("Faild to create application ", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                _TestAppointment.RetakeTestApplicationID = Application.ApplicationID;
            }
            return true;
        }
    }
}
