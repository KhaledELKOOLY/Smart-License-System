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
    public partial class frmNewLocalDrivingLicenseApplication : Form
    {

        public enum enMode { AddNew = 0, Update = 1};
        private enMode Mode;

        private int _LocalDrivingLicenseApplicationID = -1;
        private int _SelectPersonID = -1;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        public frmNewLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }

        public frmNewLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationaID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationaID;
        }
        private void _FillLicenseClassesInComoboBox()
        {
            DataTable dt = clsLicenseClass.GetAllLicenseClass();

            foreach(DataRow row in dt.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }
        }

        private void _ResetDefualtValues()
        {
            _FillLicenseClassesInComoboBox();



            if (Mode == enMode.AddNew)
            {
                lblTitle.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();
                ctrPersonCardWithFilter1.FilterFocus();
                tabApplicationInfo.Enabled = false;

                cbLicenseClass.SelectedIndex = 2;
                lblApplicationFees.Text = clsApplicationType.FindApplicationType((int)clsApplication.enApplicationType.NewDrivingLicense).ApplicationFees.ToString();
                lblApplicationDate.Text = DateTime.Now.ToShortDateString();
                lblCreatedBy.Text = clsGlobal.CurretnUser.UserName;

            }
            else
            {
                lblTitle.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                tabApplicationInfo.Enabled = true;
                btnSave.Enabled = true;

            }
           
        }


        private void _LoadLocalDrivingData()
        {
            ctrPersonCardWithFilter1.FilterEnabled = false;

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplication(_LocalDrivingLicenseApplicationID);

            if(_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No Application with ID = " + _LocalDrivingLicenseApplicationID , " Application Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrPersonCardWithFilter1.LoadPersonInfo(_LocalDrivingLicenseApplication.ApplicantPersonID);
            lblApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblApplicationDate.Text = _LocalDrivingLicenseApplication.ApplicationDate.ToString();
            cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(clsLicenseClass.FindLicenseClassID(_LocalDrivingLicenseApplication.LicenseClassID).ClassName);
            lblApplicationFees.Text = _LocalDrivingLicenseApplication.PaidFees.ToString();
            lblCreatedBy.Text = clsUser.FindByUserID(_LocalDrivingLicenseApplication.CreatedByByUserID).ToString();

        }

        private void frmNewLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if(Mode == enMode.Update)
            {
                _LoadLocalDrivingData();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int LicenseClassID = clsLicenseClass.FindClassName(cbLicenseClass.Text).LicenseClassID;

            int ActiveApplication = clsApplication.GetActiveApplicationForLicenseClass(_SelectPersonID, clsApplication.enApplicationType.NewDrivingLicense, LicenseClassID);


            if(ActiveApplication != -1)
            {
                MessageBox.Show("choose another License Class , the select person Already have an active application for the selected class with id = " + ActiveApplication," Error" ,MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;
            }


            if (!clsLicense.IsLicenseExistByPersonID(ctrPersonCardWithFilter1.PersonID, LicenseClassID))
            {
                MessageBox.Show("Person already have a License with the some application driving ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _LocalDrivingLicenseApplication.ApplicantPersonID = ctrPersonCardWithFilter1.PersonID;
            _LocalDrivingLicenseApplication.ApplicationDate = DateTime.Now;
            _LocalDrivingLicenseApplication.ApplicationTypeID = 1;
            _LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
            _LocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;
            _LocalDrivingLicenseApplication.PaidFees = Convert.ToDecimal(lblApplicationFees.Text);
            _LocalDrivingLicenseApplication.CreatedByByUserID = clsGlobal.CurretnUser.UserID;
            _LocalDrivingLicenseApplication.LicenseClassID = LicenseClassID;


            if(_LocalDrivingLicenseApplication.Save())
            {
                lblApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();

                Mode = enMode.Update;
                lblTitle.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK);

            }
            else
            {
                MessageBox.Show("Error : Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ctrPersonCardWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void ctrPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _SelectPersonID = obj;
        }

        private void frmNewLocalDrivingLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrPersonCardWithFilter1.FilterFocus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if(Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tabApplicationInfo.Enabled = true;
                tabNewLocalDriving.SelectedTab = tabNewLocalDriving.TabPages["tabApplicationInfo"];
                return;
            }

            if(ctrPersonCardWithFilter1.PersonID != -1)
            {
                btnSave.Enabled = true;
                tabApplicationInfo.Enabled = true;
                tabNewLocalDriving.SelectedTab = tabNewLocalDriving.TabPages["tabApplicationInfo"];
            }
        }
    }
}
