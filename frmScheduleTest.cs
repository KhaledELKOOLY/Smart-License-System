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
    public partial class frmScheduleTest : Form
    {
        private int _LocalDrvinglenceseApplication = -1;
        private clsManageTestType.enTestType _TestTypeID = clsManageTestType.enTestType.VisionTest;
        private int _AppointmentID = -1;

        public frmScheduleTest(int LocalDrivingLenceseApplication, clsManageTestType.enTestType TestType, int AppointmentID = -1)
        {
            InitializeComponent();
            _LocalDrvinglenceseApplication = LocalDrivingLenceseApplication;
            _TestTypeID = TestType;
            _AppointmentID = AppointmentID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            ctrScheduleTest1.TestTypeID = _TestTypeID;
            ctrScheduleTest1.LoadInfo(_LocalDrvinglenceseApplication, _AppointmentID);
        }

        private void ctrScheduleTest1_Load(object sender, EventArgs e)
        {

        }
    }
}
