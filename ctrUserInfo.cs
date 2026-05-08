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
    public partial class ctrUserInfo : UserControl
    {

        private clsUser _User;
        private int _UserID = -1;

        public int UserID
        {
            get { return _UserID; }
        }

        public ctrUserInfo()
        {
            InitializeComponent();
        }

        public void LoadUserInfo(int UserID)
        {
            _UserID = UserID;
            
            _User = clsUser.FindByUserID(UserID);

            if(_User == null)
            {
                _ResetPersonInfo();
                MessageBox.Show("No User with UserID = " + UserID.ToString() + "Error", MessageBoxButtons.OK.ToString());
                return;
            }
            _FillUserInfo();
        }


        private void _FillUserInfo()
        {
            ctrPersonCard1.LoadPersonInfo(_User.PersonID);
            lblUserName.Text = _User.UserName.ToString();
            lblUserID.Text = _User.UserID.ToString();

            if (_User.IsActive)
                lblIsActive.Text = "Yes";
            else
                lblIsActive.Text = "No";
        }

        private void _ResetPersonInfo()
        {
            ctrPersonCard1.ResetPersonInfo();
            lblUserID.Text = "????";
            lblUserName.Text = "????";
            lblIsActive.Text = "????";
        }

        private void lblUserName_Click(object sender, EventArgs e)
        {

        }
    }
}
