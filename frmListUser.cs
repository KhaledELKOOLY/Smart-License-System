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
    public partial class frmListUser : Form
    {
        private static DataTable _dtUserID;
        public frmListUser()
        {
            InitializeComponent();
        }


        private void frmListUser_Load(object sender, EventArgs e)
        {
            _dtUserID = clsUser.GetAllUser();
            dgvUser.DataSource = _dtUserID;
            cbFilterBy.SelectedIndex = 0;
            lblRecords.Text = dgvUser.Rows.Count.ToString();

            if(dgvUser.Rows.Count > 0 )
            {
                dgvUser.Columns[0].HeaderText = "UserID";
                dgvUser.Columns[0].Width = 100;

                dgvUser.Columns[1].HeaderText = "PersonID";
                dgvUser.Columns[1].Width = 100;

                dgvUser.Columns[2].HeaderText = "FullName";
                dgvUser.Columns[2].Width = 350;

                dgvUser.Columns[3].HeaderText = "UserName";
                dgvUser.Columns[3].Width = 200;

                dgvUser.Columns[4].HeaderText = "IsActive";
                dgvUser.Columns[4].Width = 120;
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();
            frmListUser_Load(null, null);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilterBy.Text == "IsActive")
            {
                txtFilterBy.Visible = false;
                cbFilterByYesandNo.Visible = true;
                cbFilterByYesandNo.Focus();
                cbFilterByYesandNo.SelectedIndex = 0;
            }

            else
            {
                txtFilterBy.Visible = (cbFilterBy.Text != "None");
                cbFilterByYesandNo.Visible = false;
                txtFilterBy.Text = "";
                txtFilterBy.Focus();

            }
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch(cbFilterBy.Text)
            {
                case "UserID":
                    FilterColumn = "UserID";
                    break;
                case "PersonID":
                    FilterColumn = "PersonID";
                    break;
                case "FullName":
                    FilterColumn = "FllName";
                    break;
                case "UserName":
                    FilterColumn = "UserName";
                    break;
                case "IsActive":
                    FilterColumn = "IsActive";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }


            if(txtFilterBy.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtUserID.DefaultView.RowFilter = "";
                lblRecords.Text = dgvUser.Rows.Count.ToString();
                return;
            }

            if(FilterColumn != "FullName" && FilterColumn != "UserName")
            {
                _dtUserID.DefaultView.RowFilter = string.Format("[{0}] = [1]", FilterColumn, txtFilterBy.Text.Trim());
            }
            else
            {
                _dtUserID.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterBy.Text.Trim());
            }

            lblRecords.Text = dgvUser.Rows.Count.ToString();
        }

        private void cbFilterByYesandNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            string FilterValue = cbFilterByYesandNo.Text;

            switch(FilterValue)
            {
                case "All":
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;
            }


            if(FilterValue == "All")
            {
                _dtUserID.DefaultView.RowFilter = "";
            }
            else
            {
                _dtUserID.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn , cbFilterByYesandNo.Text.Trim());
            }
            lblRecords.Text = _dtUserID.Rows.Count.ToString();
        }

        private void showDetaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm2 = new frmUserInfo((int)dgvUser.CurrentRow.Cells[0].Value);
            frm2.ShowDialog();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm3 = new frmAddUpdateUser();
            frm3.ShowDialog();
            frmListUser_Load(null, null);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm4 = new frmAddUpdateUser((int)dgvUser.CurrentRow.Cells[0].Value);
            frm4.ShowDialog();
            frmListUser_Load(null, null);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (clsUser.DeleteUser((int)dgvUser.CurrentRow.Cells[0].Value))
            {
                MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButtons.OK);
                frmListUser_Load(null, null);
            }
            else
            {
                MessageBox.Show("User is not deleted due to date connected to it ", "Eaild", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void changeUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm5 = new frmChangePassword((int)dgvUser.CurrentRow.Cells[0].Value);
            frm5.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
