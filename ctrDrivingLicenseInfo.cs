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
using System.IO;

namespace Smart_License_System
{
    public partial class ctrDrivingLicenseInfo : UserControl
    {
        private int _LicenseID;
        private clsLicense _License;




        public ctrDrivingLicenseInfo()
        {
            InitializeComponent();
        }

        public int LicenseID
        {
            get { return _LicenseID; }
        }

        public clsLicense SelectedLicenseInfo
        {
            get { return _License; }
        }

        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gendor == 0)
                pictureBox1.Image = Resources.Male;
            else
                pictureBox1.Image = Resources.Famale;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pictureBox1.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath , "Error" ,MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void LoadInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.FindLicense(_LicenseID);
            if (_License == null)
            {
                MessageBox.Show("Could not find License ID = " + _LicenseID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }

            lblLicenseID.Text = _License.LicenseID.ToString();
            lblIsActive.Text = _License.IsActive ? "Yes" : "No";
 
            lblClass.Text = _License.LicenseClassInfor.ClassName;
            lblName.Text = _License.DriverInfo.PersonInfo.FirstName + " " + _License.DriverInfo.PersonInfo.SecondName + " " + _License.DriverInfo.PersonInfo.ThirdName + " " + _License.DriverInfo.PersonInfo.LastName;
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            lblGendor.Text = _License.DriverInfo.PersonInfo.Gendor == 0 ? "Male" : "Female";
            lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToString();
            lblDriver.Text = _License.DriverID.ToString();

            lblIssueDate.Text = _License.IssueDate.ToString();
            lblExpiorationDate.Text = _License.ExpirationDate.ToString();
            lblIssueReason.Text = _License.IssueReasonText;
            lblNotes.Text = _License.Notes == "" ? "No Notes" : _License.Notes;
            _LoadPersonImage();


        }

        private void ctrDrivingLicenseInfo_Load(object sender, EventArgs e)
        {

        }

        private void gbDrivingLicenseInfo_Enter(object sender, EventArgs e)
        {

        }
    }
}
