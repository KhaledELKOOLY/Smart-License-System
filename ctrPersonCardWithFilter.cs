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
    public partial class ctrPersonCardWithFilter : UserControl
    {
        public event Action<int> OnPersonSelected;
        protected virtual void PersonSeleted(int PersonID)
        {
            Action<int> handler = OnPersonSelected;

            if(handler != null)
            {
                handler(PersonID);
            }
        }

        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {
            get { return _ShowAddPerson; }

            set { _ShowAddPerson = value;
                btnAddPerson.Visible = _ShowAddPerson;
            }
        }

        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get { return _FilterEnabled; }

            set
            {
                _FilterEnabled = value;
                gpbFilterBy.Enabled = _FilterEnabled;
            }
        }

        
        public ctrPersonCardWithFilter()
        {
            InitializeComponent();
        }
        private int _PersonID = -1;
        public int PersonID
        {
            get { return ctrPersonCard1.PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return ctrPersonCard1.SelectedPersonInfo; }
        }

        public void LoadPersonInfo(int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterBy.Text = PersonID.ToString();
            _FindNow();
        }

        private void _FindNow()
        {
            switch(cbFilterBy.Text)
            {
                case "PersonID":
                    ctrPersonCard1.LoadPersonInfo(int.Parse(txtFilterBy.Text));
                    break;
                case "National No":
                    ctrPersonCard1.LoadPersonInfo(txtFilterBy.Text);
                    break;
            }

            if(OnPersonSelected != null && _FilterEnabled)
            {
                OnPersonSelected(ctrPersonCard1.PersonID);
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm1 = new frmAddUpdatePerson();
            frm1.DataBack += DataBackEvent;
        }
        private void DataBackEvent(object sender, int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterBy.Text = PersonID.ToString();
            ctrPersonCard1.LoadPersonInfo(PersonID);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Text = "";
            txtFilterBy.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some Fileds are not Valide! , Put the mouse over the red ico", MessageBoxButtons.OK.ToString());
                return;
            }
            _FindNow();
        }

        private void ctrPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;

            txtFilterBy.Focus();
        }

        private void txtFilterBy_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtFilterBy.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilterBy, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(txtFilterBy, null);
            }
        }

        public void FilterFocus()
        {
            txtFilterBy.Focus();
        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)13)
            {
                btnSearch.PerformClick();
            }

            if(cbFilterBy.Text == "PersonID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsDigit(e.KeyChar);
            }
        }

        
    }
}
