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
    public partial class ctrPersonCard : UserControl
    {
        private clsPerson _Person;
        private int _PersonID = -1;

        public int PersonID
        {
            get { return _PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return _Person; }
        }


        public ctrPersonCard()
        {
            InitializeComponent();
        }

        public void LoadPersonInfo(int PersonID)
        {
            _Person = clsPerson.Find(PersonID);

            if(_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person With Person ID = " + PersonID.ToString() + "Error", MessageBoxButtons.OKCancel.ToString());
                return;
            }

            _FillPersonInfo();
        }

        public void LoadPersonInfo(string NationalNo)
        {
            _Person = clsPerson.Find(NationalNo);

            if(_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person With NationalNo = " + NationalNo.ToString() + "Error", MessageBoxButtons.OKCancel.ToString());
                return;
            }
            _FillPersonInfo();
        }

        public void ResetPersonInfo()
        {
            lblPersonID.Text = "[????]";
            lblFirstName.Text = "[????]";
            lblSecondName.Text = "[????]";
            lblThirdName.Text = "[????]";
            lblLastName.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblGendor.Text = "[????]";
            lblEmail.Text = "[????]";
            lblAddress.Text = "[????]";
            lblDateOfBirth.Text = "[????]";
            lblPhone.Text = "[????]";
            lblCountry.Text = "[????]";
            pcbPersonCard.Image = Resources.Male;
        }

        private void _FillPersonInfo()
        {
            likEditPersonInfo.Enabled = true;
            _PersonID = _Person.PersonID;
            lblPersonID.Text = _Person.PersonID.ToString();
            lblFirstName.Text = _Person.FirstName;
            lblSecondName.Text = _Person.SecondName;
            lblThirdName.Text = _Person.ThirdName;
            lblLastName.Text = _Person.LastName;
            lblNationalNo.Text = _Person.NationalNo;
            lblGendor.Text = _Person.Gendor == 0 ? "Male" : "Famale";
            lblEmail.Text = _Person.Email;
            lblPhone.Text = _Person.phone;
            lblAddress.Text = _Person.Address;
            lblCountry.Text = clsCountry.Find(_Person.NationalityCountryID).CountryName;

            _LoadPersonImage();
        }

        private void _LoadPersonImage()
        {
            if(_Person.Gendor == 0)
            {
                pcbPersonCard.Image = Resources.Male;
            }
            else
            {
                pcbPersonCard.Image = Resources.Famale;
            }

            string ImagePath = _Person.ImagePath;

            if(ImagePath != "")
            {
                if(File.Exists(ImagePath))
                {
                    pcbPersonCard.ImageLocation = ImagePath;
                }
                else
                {
                    MessageBox.Show("Could Not Find this image : = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void likEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(_PersonID);

            frm.ShowDialog();

            LoadPersonInfo(_PersonID);
        }

        private void ctrPersonCard_Load(object sender, EventArgs e)
        {

        }
    }
}
