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
    public partial class frmAddUpdatePerson : Form
    {

        public delegate void DataBackEventHander(object sender, int PersonID);
        public event DataBackEventHander DataBack;

        public enum enMode { AddNew = 0, Update = 1};
        public enum enGendor { Male = 0, Female = 1};

        private enMode _Mode;
        private int _PersonID = -1;
        clsPerson Person;
        public frmAddUpdatePerson()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddUpdatePerson(int PersonID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _PersonID = PersonID;
        }

        private void _ResetDefualtValues()
        {
            _FillCountriesInComobo();

            if(_Mode == enMode.AddNew)
            {
                lblAddUpdate.Text = "Add New Person";
                Person = new clsPerson();
            }
            else
            {
                lblAddUpdate.Text = "Update Person";
            }

            if(rdMale.Checked)
            {
                picAddUpdate.Image = Resources.Male;
            }
            else
            {
                picAddUpdate.Image = Resources.Famale;
            }

            lnkRemove.Visible = (picAddUpdate.ImageLocation != null);

            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);

            cmbCountry.SelectedIndex = cmbCountry.FindString("Egypt");


            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            rdMale.Checked = true;


        }

        private void _FillCountriesInComobo()
        {
            DataTable dtCountry = clsCountry.GetAllCountries();
            foreach (DataRow row in dtCountry.Rows)
            {
                cmbCountry.Items.Add(row["CountryName"]);
            }
        }

        private void _LoadData()
        {
            Person = clsPerson.Find(_PersonID);

            if(Person == null)
            {
                MessageBox.Show("No Person With ID = " + _PersonID + "Person Not Found", MessageBoxButtons.OKCancel.ToString());
                this.Close();
                return;
            }

            lblPersonID.Text = _PersonID.ToString();
            txtFirstName.Text = Person.FirstName;
            txtSecondName.Text = Person.SecondName;
            txtThirdName.Text = Person.ThirdName;
            txtLastName.Text = Person.LastName;
            txtNationalNo.Text = Person.NationalNo;
            dtpDateOfBirth.Value = Person.DateOfBirth;

            if(Person.Gendor == 0)
            {
                rdMale.Checked = true;
            }
            else
            {
                rdFamale.Checked = true;
            }

            txtAddress.Text = Person.Address;
            txtPhone.Text = Person.phone;
            txtEmail.Text = Person.Email;
            cmbCountry.SelectedIndex = cmbCountry.FindString(Person.CountryInfo.CountryName);

            if(Person.ImagePath != null)
            {
                picAddUpdate.ImageLocation = Person.ImagePath;
            }

            lnkRemove.Visible = (Person.ImagePath != "");
           
        }
        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if(_Mode == enMode.Update)
            {
                _LoadData();
            }
        }

        private bool _HandlePersonImage()
        {
            if (Person.ImagePath != picAddUpdate.ImageLocation)
            {
                if (Person.ImagePath != "")
                {
                    try
                    {
                        File.Delete(Person.ImagePath);
                    }
                    catch (IOException)
                    {

                    }

            }

                if (picAddUpdate.ImageLocation != null)
                {
                    string SourceImagefile = picAddUpdate.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImagefile))
                    {
                        picAddUpdate.ImageLocation = SourceImagefile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image file", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }


                }

        }
         return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Same fileds are not vilde!, put the mouse over the red icon", MessageBoxButtons.OK.ToString());
                return;
            }

            if (!_HandlePersonImage())
                return;



            int NationalityCountryID = clsCountry.Find(cmbCountry.Text).CountryID;


            Person.FirstName = txtFirstName.Text.Trim();
            Person.SecondName = txtSecondName.Text.Trim();
            Person.ThirdName = txtThirdName.Text.Trim();
            Person.LastName = txtLastName.Text.Trim();
            Person.NationalNo = txtNationalNo.Text.Trim();
            Person.Email = txtEmail.Text.Trim();
            Person.phone = txtPhone.Text.Trim();
            Person.Address = txtAddress.Text.Trim();
            Person.DateOfBirth = dtpDateOfBirth.Value;

            if(rdMale.Checked)
            {
                Person.Gendor = (short)enGendor.Male;
            }
            else
            {
                Person.Gendor = (short)enGendor.Female;
            }

            Person.NationalityCountryID = NationalityCountryID;

            if(picAddUpdate.ImageLocation != null)
            {
                Person.ImagePath = picAddUpdate.ImageLocation;
            }
            else
            {
                Person.ImagePath = "";
            }
            
            if(Person.Save())
            {
                lblPersonID.Text = Person.PersonID.ToString();

                _Mode = enMode.Update;
                lblAddUpdate.Text = "Update Person";

                MessageBox.Show("Data Saved Successfully." , "Saved", MessageBoxButtons.OKCancel, MessageBoxIcon.Information );
                DataBack?.Invoke(this, Person.PersonID);
            }
            else
            {
                MessageBox.Show("Error : Data is Not Seved Successfylly.", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void rdMale_CheckedChanged(object sender, EventArgs e)
        {
            if(picAddUpdate.ImageLocation == null)
            {
                picAddUpdate.Image = Resources.Male;
            }
        }

        private void rdFamale_CheckedChanged(object sender, EventArgs e)
        {
            if(picAddUpdate.ImageLocation == null)
            {
                picAddUpdate.Image = Resources.Famale;
            }
        }

        private void lnkSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string SelecteFilePath = openFileDialog1.FileName;
                picAddUpdate.Load(SelecteFilePath);
                lnkRemove.Visible = true;
            }
        }

        private void lnkRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            picAddUpdate.ImageLocation = null;

            if(rdMale.Checked)
            {
                picAddUpdate.Image = Resources.Male;
            }
            else
            {
                picAddUpdate.Image = Resources.Famale;
            }

            lnkRemove.Visible = false;
        }

        //private void InitializeComponent()
        //{
        //    this.SuspendLayout();
        //    // 
        //    // frmAddUpdatePerson
        //    // 
        //    this.ClientSize = new System.Drawing.Size(549, 343);
        //    this.Name = "frmAddUpdatePerson";
        //    this.ResumeLayout(false);

        //}

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {

            if (txtEmail.Text.Trim() == "")
                return;

            if(!clsValidation.ValidationEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Invalid Email Address Format!");
            }
            else
            {
                errorProvider1.SetError(txtEmail, null);
            }
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }


            if(txtNationalNo.Text.Trim() != Person.NationalNo && clsPerson.ispersonexist(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "National Number is Used for another person");
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }
        }
    }
}
