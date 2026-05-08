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
    public partial class frmAddUpdateUser : Form
    {

        public enum enMode { AddNew = 0, Update = 1};
        private enMode _Mode;
        private int _UserID = -1;
        clsUser User;
        
        public frmAddUpdateUser()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();

            _UserID = UserID;
            _Mode = enMode.Update;
        }


        private void _ResetDefultValues()
        {
            if (_Mode == enMode.AddNew)
            {
                label1.Text = "Add New User";
                this.Text = "Add New User";
                User = new clsUser();

                tabLoginInfo.Enabled = false;

                ctrPersonCardWithFilter1.FilterFocus();
            }
            else
            {
                label1.Text = "Update User";
                this.Text = "Update User";

                tabLoginInfo.Enabled = true;
                btnSave.Enabled = true;
            }

            txtUserName.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            chckIsActive.Checked = true;
        }

        private void _LoadData()
        {
            User = clsUser.FindByUserID(_UserID);

            ctrPersonCardWithFilter1.FilterEnabled = false;

            if(User == null)
            {
                MessageBox.Show("No User With ID = " + _UserID + "User Not Found ", MessageBoxButtons.OK.ToString());
                this.Close();
                return;
            }

            lblUserID.Text = User.UserID.ToString();
            txtUserName.Text = User.UserName;
            txtPassword.Text = User.Password;
            txtConfirmPassword.Text = User.Password;
            chckIsActive.Checked = User.IsActive;
            ctrPersonCardWithFilter1.LoadPersonInfo(User.PersonID);

        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {

            _ResetDefultValues();

            if(_Mode == enMode.Update)
            {
                _LoadData();
                
            }
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            if(_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tabLoginInfo.Enabled = true;
                tabAddUpdateUser.SelectedTab = tabAddUpdateUser.TabPages["tabLoginInfo"];
                return;

            }

            if(ctrPersonCardWithFilter1.PersonID != -1)
            {
                if(clsUser.isUserExistForPersonID(ctrPersonCardWithFilter1.PersonID))
                {
                    MessageBox.Show("Selected Person already has a user , shoose another one.", "Successflly.", MessageBoxButtons.OK);
                    ctrPersonCardWithFilter1.FilterFocus();
                }
                else
                {
                    btnSave.Enabled = true;
                    tabLoginInfo.Enabled = true;
                    tabAddUpdateUser.SelectedTab = tabAddUpdateUser.TabPages["tabLoginInfo"];
                }


            }

            else
            {
                MessageBox.Show("Please Selected a Person ", "Select  a person ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrPersonCardWithFilter1.FilterFocus();
            }
        }

        private void tabLoginInfo_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide !, put the mouse over the red icon ", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            User.PersonID = ctrPersonCardWithFilter1.PersonID;
            User.UserName = txtUserName.Text.Trim();
            User.Password = txtPassword.Text.Trim();
            User.IsActive = chckIsActive.Checked;

            if(User.Save())
            {
                lblUserID.Text = User.UserID.ToString();
                _Mode = enMode.Update;
                label1.Text = "Update User";
                this.Text = "Update User";

                MessageBox.Show("Data Saved Successflly.", "Saved ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error : Data Is Not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {

            if(string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtUserName, null);

            }
            if (txtUserName.Text.Trim() != User.UserName && clsUser.isUserExist(txtUserName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "User Name is Used for another User");
            }
            else
            {
                errorProvider1.SetError(txtUserName, null);
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtPassword, null);
            }

            if(txtPassword.Text.Trim() != User.Password && clsUser.isUserExistPasswords(txtPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Password is Used for another User");
            }
            else
            {
                errorProvider1.SetError(txtPassword, null);
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if(txtConfirmPassword.Text.Trim() != txtPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "confirm password is not found agan password");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
