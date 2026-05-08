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
using System.IO;

namespace Smart_License_System
{
    public partial class frmUserName : Form
    {
       
       
        public frmUserName()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUser user = clsUser.FindByUserNameAndPassword(txtUserName.Text, txtPassword.Text);
            if (user != null)
            {
                if (chRememberMy.Checked)
                {
                    clsGlobal.RememberUsernameAndPassword(txtUserName.Text, txtPassword.Text);
                }
                else
                {
                    clsGlobal.RememberUsernameAndPassword("", "");
                }

                if(!user.IsActive)
                {
                    MessageBox.Show("Your account is not active. Please contact administrator.", MessageBoxButtons.OK.ToString());
                    return;
                }


                clsGlobal.CurretnUser = user;
                this.Hide();
                frmList frm = new frmList(this);
                frm.ShowDialog();
            }
            else
            {
                txtUserName.Focus();
                MessageBox.Show("Invalid username or password. Please try again.", MessageBoxButtons.OK.ToString());
            }
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        

        private void frmUserName_Load(object sender, EventArgs e)
        {

            string UserName = "", Password = "";
            if(clsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                txtUserName.Text = UserName;
                txtPassword.Text = Password;
                chRememberMy.Checked = true;
            }
            else
            {
                chRememberMy.Checked = false;
            }
        }
    }
}
