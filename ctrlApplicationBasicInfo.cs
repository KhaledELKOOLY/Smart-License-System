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
    public partial class ctrlApplicationBasicInfo : UserControl
    {

        private clsApplication _Application;
        private int _ApplicationID = -1;

        public int ApplicationID
        {
            get { return _ApplicationID; }
        }

        public clsApplication ApplicationSelectInfo
        {
            get { return _Application; }
        }



        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
        }


        public void LoadApplicationInfo(int ApplicationID)
        {
            _Application = clsApplication.FindBaseApplication(ApplicationID);

            if(_Application == null)
            {
                ResetApplicationInfo();
                MessageBox.Show("No Application With ApplicationID = " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FillApplicationInfo();

        }

        public void ResetApplicationInfo()
        {
            lblID.Text = "[???]";
            lblStatus.Text = "[???]";
            lblFees.Text = "[$$$]";
            lblType.Text = "[???]";
            lblApplicant.Text = "[????]";
            lblDate.Text = "[??/??/????]";
            lblStatusDate.Text = "[??/??/????]";
            lblCreatedBy.Text = "[????]";
        }


        private void FillApplicationInfo()
        {
            likApplicationInfo.Enabled = true;
            _ApplicationID = _Application.ApplicationID;
            lblID.Text = _Application.ApplicationID.ToString();
            lblStatus.Text = _Application.StatusText;
            lblFees.Text = _Application.PaidFees.ToString();
            lblType.Text = _Application.ApplicationTypeInfo.ApplicationTypeTitle; 
            lblApplicant.Text = _Application.ApplicationFullName;
            lblDate.Text = _Application.ApplicationDate.ToString();
            lblStatusDate.Text = _Application.LastStatusDate.ToString();
            lblCreatedBy.Text = _Application.CreatedByUserInfo.UserName;

        }


        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void likApplicationInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonDetils frm = new frmShowPersonDetils(_Application.PersonInfo.PersonID);

            frm.ShowDialog();
        }
    }
}
