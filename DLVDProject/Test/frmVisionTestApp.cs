using DLVDProject.Properties;
using DLVDProject.Tests;
using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLVDProject
{
    public partial class frmVisionTestApp : Form
    {

        private DataTable _dtLicenseTestAppointments;
        private int _LocalDrivingLicenseApplicationID;
        private clsTestTypes.enTestType _TestType = clsTestTypes.enTestType.VisionTest;

        clsLocalDrivingLicenseApplications_View _ApplicationsView;
        clsPerson _Person;
        LocalDrivingLicenseApplications _LocalApplications;
        clsApplicationTypes _applicationtype;
        clsApplications _Application;

        //int _LDLApplicationID;
        public frmVisionTestApp(int ID , clsTestTypes.enTestType TestType)
        {
            _LocalDrivingLicenseApplicationID = ID;
            _TestType = TestType;
            InitializeComponent();
        }

        private void ctrVisionTestApp1_Load(object sender, EventArgs e)
        {
        }

        void AssignValuesToVisionTestControl()
        {

            ctrVisionTestApp.lbDLAPP.Text = _ApplicationsView.LocalDrivingLicenseApplicationID.ToString();
            ctrVisionTestApp.lbAppliedForLicense.Text = _ApplicationsView.ClassName.ToString();
            ctrVisionTestApp.lbPassedTests.Text = _ApplicationsView.PassedTestCount.ToString();
            ctrVisionTestApp.lbApplicationID.Text = _LocalApplications.ApplicationID.ToString();
            ctrVisionTestApp.lbStatus.Text = _ApplicationsView.Status.ToString();
            ctrVisionTestApp.lbFees.Text = _Application.PaidFees.ToString();
            ctrVisionTestApp.lbType.Text = _applicationtype.ApplicationTypeTitle.ToString();
            ctrVisionTestApp.lbApplicant.Text = _Person.FirstName.ToString() + " " + _Person.SecondName.ToString() + " " + _Person.LastName.ToString();
            ctrVisionTestApp.lbDate.Text = _ApplicationsView.ApplicationDate.ToString();
            ctrVisionTestApp.lbStatus.Text = _ApplicationsView.Status.ToString();
            ctrVisionTestApp.lbCreatedBy.Text = clsGlobalClass.users.UserName;
            


        }

        void Refresh()
        {
            int id = Convert.ToInt32(ctrVisionTestApp.lbDLAPP.Text);
            DGVAppointmentsList.DataSource = clsTestAppointments.GetData(id,(int)_TestType);
            Lbrecord.Text = DGVAppointmentsList.Rows.Count.ToString();

            if (DGVAppointmentsList.Rows.Count > 0)
            {
                DGVAppointmentsList.Columns[0].HeaderText = "Appointment ID";
                DGVAppointmentsList.Columns[0].Width = 150;

                DGVAppointmentsList.Columns[1].HeaderText = "Appointment Date";
                DGVAppointmentsList.Columns[1].Width = 200;
                
                DGVAppointmentsList.Columns[2].HeaderText = "Paid Fees";
                DGVAppointmentsList.Columns[2].Width = 150;
                
                DGVAppointmentsList.Columns[3].HeaderText = "Is Locked";
                DGVAppointmentsList.Columns[3].Width = 100;
                DGVAppointmentsList.Width = 700;
            }


        }

        private void _LoadTestTypeImageAndTitle()
        {
            switch (_TestType)
            {

                case clsTestTypes.enTestType.VisionTest:
                    {
                        lblTitle.Text = "Vision Test Appointments";
                        this.Text = lblTitle.Text;
                        //pbTestTypeImage.Image = Resources.Vision_512;
                        break;
                    }

                case clsTestTypes.enTestType.WrittenTest:
                    {
                        lblTitle.Text = "Written Test Appointments";
                        this.Text = lblTitle.Text;
                        //pbTestTypeImage.Image = Resources.Written_Test_512;
                        break;
                    }
                case clsTestTypes.enTestType.StreetTest:
                    {
                        lblTitle.Text = "Street Test Appointments";
                        this.Text = lblTitle.Text;
                        //pbTestTypeImage.Image = Resources.driving_test_512;
                        break;
                    }
            }
        }

        private void frmVisionTestApp_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImageAndTitle();   
            
            if ((_ApplicationsView = clsLocalDrivingLicenseApplications_View.Find(_LocalDrivingLicenseApplicationID)) == null) return;
            _LocalApplications = LocalDrivingLicenseApplications.Find(_LocalDrivingLicenseApplicationID);
            _Application = clsApplications.Find(_LocalApplications.ApplicationID);
            _applicationtype = clsApplicationTypes.Find(_Application.ApplicationTypeID);
            _Person = clsPerson.Find(_ApplicationsView.NationalNo);
            AssignValuesToVisionTestControl();
            Refresh();
        }
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (_LocalApplications.IsThereAnActiveScheduledTest(_TestType))
            {
                MessageBox.Show("Person Already have an active appointment for this test, You cannot add new appointment", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Refresh();
                return;
            }

            clsTest LastTest = _LocalApplications.GetLastTestPerTestType(_TestType);

            if (LastTest == null)
            {
                
                frmVisionTest frmVisiionTest1 = new frmVisionTest(-1, _ApplicationsView, _Person, _Application
                    , _applicationtype, _LocalApplications, _TestType);
                frmVisiionTest1.ShowDialog();
                Refresh();

                return;
            }

            //if person already passed the test s/he cannot retak it.
            if (LastTest.TestResult == true)
            {
                MessageBox.Show("This person already passed this test before, you can only retake faild test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            frmVisionTest frmVisiionTest = new frmVisionTest(-1,_ApplicationsView, _Person, _Application
                , _applicationtype, _LocalApplications,_TestType);
            frmVisiionTest.ShowDialog();    
            Refresh();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTakeTestVision frmTakeTest = new frmTakeTestVision((int)DGVAppointmentsList.CurrentRow.Cells[0].Value, _ApplicationsView, _Person, _Application
                , _applicationtype, _LocalApplications );
            frmTakeTest.ShowDialog();
            Refresh();
        }

        private void DGVAppointmentsList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                bool isLocked = Convert.ToBoolean(DGVAppointmentsList.Rows[e.RowIndex].Cells["IsLocked"].Value);

                if (isLocked)
                    DGVAppointmentsList.ContextMenuStrip = null;
                else
                    DGVAppointmentsList.ContextMenuStrip = contextMenuStrip1;
            }
        }

        private void takeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)DGVAppointmentsList.CurrentRow.Cells[0].Value;

            frmVisionTest frmVisiionTest = new frmVisionTest((int)DGVAppointmentsList.CurrentRow.Cells[0].Value,_ApplicationsView, _Person, _Application
              , _applicationtype, _LocalApplications,_TestType , TestAppointmentID);
            frmVisiionTest.ShowDialog(); Refresh();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
