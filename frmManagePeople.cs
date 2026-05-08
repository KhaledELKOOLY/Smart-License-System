using clsDVDLBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace Smart_License_System
{
    public partial class frmManagePeople : Form
    {
        private static DataTable _dtAllPeople = clsPerson.GetPeople();
        private DataTable _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName",
                                                                       "DateOfBirth", "Gendor", "Address", "Phone","Email", "NationalityCountryID");

        public frmManagePeople()
        {
            InitializeComponent();
        }

        private void _RefrshPersonInfo()
        {
            
           

            dgvManagePeople.DataSource = clsPerson.GetPeople();
            lblRecords.Text = dgvManagePeople.Rows.Count.ToString();

           
        }

        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            dgvManagePeople.DataSource = _dtPeople;
            cmbFilterBy.SelectedIndex = 0;

            lblRecords.Text = dgvManagePeople.Rows.Count.ToString();

            if(dgvManagePeople.Rows.Count > 0)
            {
                dgvManagePeople.Columns[0].HeaderText = "PersonID";
                dgvManagePeople.Columns[0].Width = 70;

                dgvManagePeople.Columns[1].HeaderText = "NationalNo";
                dgvManagePeople.Columns[1].Width = 70;

                dgvManagePeople.Columns[2].HeaderText = "FirstName";
                dgvManagePeople.Columns[2].Width = 110;

                dgvManagePeople.Columns[3].HeaderText = "SecondName";
                dgvManagePeople.Columns[3].Width = 110;

                dgvManagePeople.Columns[4].HeaderText = "ThirdName";
                dgvManagePeople.Columns[4].Width = 110;

                dgvManagePeople.Columns[5].HeaderText = "LastName";
                dgvManagePeople.Columns[5].Width = 110;

                dgvManagePeople.Columns[6].HeaderText = "DateOfBirth";
                dgvManagePeople.Columns[6].Width = 140;

                dgvManagePeople.Columns[7].HeaderText = "Gendor";
                dgvManagePeople.Columns[7].Width = 80;

                dgvManagePeople.Columns[8].HeaderText = "Address";
                dgvManagePeople.Columns[8].Width = 110;

                dgvManagePeople.Columns[9].HeaderText = "Phone";
                dgvManagePeople.Columns[9].Width = 110;

                dgvManagePeople.Columns[10].HeaderText = "Email";
                dgvManagePeople.Columns[10].Width = 110;

                dgvManagePeople.Columns[11].HeaderText = "NationalityCountryID";
                dgvManagePeople.Columns[11].Width = 100;
            }
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch(cmbFilterBy.Text)
            {
                case "PersonID":
                    FilterColumn = "PersonID";
                    break;
                case "NationalNo":
                    FilterColumn = "NationalNo";
                    break;
                case "FirstName":
                    FilterColumn = "FirstName";
                    break;
                case "SecondName":
                    FilterColumn = "SecondName";
                    break;
                case "ThirdName":
                    FilterColumn = "ThirdName";
                    break;
                case "LastName":
                    FilterColumn = "LastName";
                    break;
                case "DateOfBirth":
                    FilterColumn = "DateOfBirth";
                    break;
                case "Gendor":
                    FilterColumn = "Gendor";
                    break;
                case "Address":
                    FilterColumn = "Address";
                    break;
                case "Phone":
                    FilterColumn = "Phone";
                    break;
                case "Email":
                    FilterColumn = "Email";
                    break;
                case "NationalityCountryID":
                    FilterColumn = "NationalityCountryID";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }


            if(txtFilterBy.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtPeople.DefaultView.RowFilter = "";

                lblRecords.Text = dgvManagePeople.Rows.Count.ToString();
                return;
            }

            if(FilterColumn == "PersonID")
            {
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterBy.Text.Trim());
            }
            else
            {
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterBy.Text.Trim());
            }
            lblRecords.Text = dgvManagePeople.Rows.Count.ToString();
               
        }

        private void cmbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Visible = (cmbFilterBy.Text != "None");

            if(txtFilterBy.Visible)
            {
                txtFilterBy.Text = "";
                txtFilterBy.Focus();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson();

            frm.ShowDialog();

            _RefrshPersonInfo();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.ShowDialog();
            _RefrshPersonInfo();
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int showDetails = (int)dgvManagePeople.CurrentRow.Cells[0].Value;

            frmShowPersonDetils frm3 = new frmShowPersonDetils(showDetails);
            frm3.ShowDialog();


        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvManagePeople.CurrentRow.Cells[0].Value;

            frmAddUpdatePerson frm2 = new frmAddUpdatePerson(PersonID);
            frm2.ShowDialog();
            _RefrshPersonInfo();



        }

        private void deletedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you event to delete Person [" + dgvManagePeople.CurrentRow.Cells[0].Value.ToString() + "]","Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {

                if (clsPerson.DeletePerson((int)dgvManagePeople.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Person Deleted Successfully.", "Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefrshPersonInfo();
                }
                else
                {
                    MessageBox.Show("Person was not deleted it has data linked to it.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
