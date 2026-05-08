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
    public partial class ctrInternationalLicenses : UserControl
    {
        private int _InternationalLicenseID;

        private clsInternationalLicense _InternationalLicense;


        public ctrInternationalLicenses()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {
            if(_InternationalLicense.DriverInfo.PersonInfo.Gendor == 0)
            {
                pictureBox1.Image = Resources.Male;
            }
            else
            {
                pictureBox1.Image = Resources.Famale;
            }

            string ImagePath = _InternationalLicense.DriverInfo.PersonInfo.ImagePath;

            if(ImagePath != "")
            {
                if(File.Exists(ImagePath))
                {
                    pictureBox1.Load(ImagePath);
                }
                else
                {
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void LoadInfo(int InternationalLicenseID)
        {
            _InternationalLicenseID = InternationalLicenseID;
            _InternationalLicense = clsInternationalLicense.FindInternationalLicense(_InternationalLicenseID);

            if(_InternationalLicense != null)
            { 
                MessageBox.Show("Could not find this International License ID: = " + _InternationalLicenseID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
                return;
            }

            
            lblIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";
            lblName.Text = _InternationalLicense.DriverInfo.PersonInfo.FirstName + " " + _InternationalLicense.DriverInfo.PersonInfo.SecondName + " " + _InternationalLicense.DriverInfo.PersonInfo.ThirdName + " " + _InternationalLicense.DriverInfo.PersonInfo.LastName;
            lblIntLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lblNationalNo.Text = _InternationalLicense.DriverInfo.PersonInfo.NationalNo.ToString();
            lblIssueDate.Text = _InternationalLicense.IssueDate.ToString();
            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
            lblDateOfBirth.Text = _InternationalLicense.DriverInfo.PersonInfo.DateOfBirth.ToString();
            lblDriverID.Text = _InternationalLicense.DriverID.ToString();
            lblExprationDate.Text = _InternationalLicense.ExpirationDate.ToString();
            lblGendor.Text = _InternationalLicense.DriverInfo.PersonInfo.Gendor == 0 ? "Female" : "Male";
            _LoadPersonImage();
        }

        private void gbDriverInternationaLicenaeInfo_Enter(object sender, EventArgs e)
        {

        }
    }
}
