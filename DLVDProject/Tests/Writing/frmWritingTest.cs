using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLVDProject.Tests.Writing
{
    public partial class frmWritingTest : Form
    {
        clsLocalDrivingLicenseApplications_View _ApplicationsView;
        clsPerson _Person;
        LocalDrivingLicenseApplications _LocalApplications;
        clsApplicationTypes _applicationtype;
        clsApplications _Application;

        enum enMode { Add, Update, };
        enMode Mode;
        int _AppointmentID;
        clsTestAppointments _Appointments = new clsTestAppointments();
        public frmWritingTest(int AppointmentID, clsLocalDrivingLicenseApplications_View localView, clsPerson person,
            clsApplications application, clsApplicationTypes applictiontype, LocalDrivingLicenseApplications local)
        {
            InitializeComponent();
            _AppointmentID = AppointmentID;
            _Person = person;
            _LocalApplications = local;
            _ApplicationsView = localView;
            _Application = application;
            _applicationtype = applictiontype;
            if (AppointmentID == -1)
            {
                Mode = enMode.Add;
            }

            else
            {
                Mode = enMode.Update;
            }
        } 

        private void ctrVisionTestApp_Load(object sender, EventArgs e)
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

        private void DGVAppointmentsList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void frmWritingTest_Load(object sender, EventArgs e)
        {

        }
    }
}
