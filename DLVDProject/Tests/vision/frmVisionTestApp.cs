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
        clsLocalDrivingLicenseApplications_View _ApplicationsView;
        clsPerson _Person;
        LocalDrivingLicenseApplications _LocalApplications;
        clsApplicationTypes _applicationtype;
        clsApplications _Application;

        int _LDLApplicationID;
        public frmVisionTestApp(int ID)
        {
            _LDLApplicationID = ID;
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
            DGVAppointmentsList.DataSource = clsTestAppointments.GetData(Convert.ToInt32(ctrVisionTestApp.lbDLAPP.Text));
        }

        private void frmVisionTestApp_Load(object sender, EventArgs e)
        {
            // DGVAppointmentsList.DataSource = clsTestAppointments.GetData_View();

            if ((_ApplicationsView = clsLocalDrivingLicenseApplications_View.Find(_LDLApplicationID)) == null) return;
            _LocalApplications = LocalDrivingLicenseApplications.Find(_LDLApplicationID);
            _Application = clsApplications.Find(_LocalApplications.ApplicationID);
            _applicationtype = clsApplicationTypes.Find(_Application.ApplicationTypeID);
            _Person = clsPerson.Find(_ApplicationsView.NationalNo);
            AssignValuesToVisionTestControl();
            Refresh();
        }
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            
          clsTestAppointments testApp = clsTestAppointments.FindByLDLAppID(Convert.ToInt32(ctrVisionTestApp.lbDLAPP.Text));
            if (testApp!= null  && testApp.IsLocked == false )
            {
                 MessageBox.Show("person has already an active appointment . Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (testApp != null && testApp.IsLocked == true)
            {
                MessageBox.Show("Person Has already passed this test", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmVisiionTest frmVisiionTest = new frmVisiionTest(-1,_ApplicationsView, _Person, _Application
                , _applicationtype, _LocalApplications);
            frmVisiionTest.ShowDialog();    
        }

        private void ctrVisionTestApp_Load(object sender, EventArgs e)
        {

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTakeTest frmTakeTest = new frmTakeTest((int)DGVAppointmentsList.CurrentRow.Cells[0].Value, _ApplicationsView, _Person, _Application
                , _applicationtype, _LocalApplications);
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
            frmVisiionTest frmVisiionTest = new frmVisiionTest((int)DGVAppointmentsList.CurrentRow.Cells[0].Value,_ApplicationsView, _Person, _Application
              , _applicationtype, _LocalApplications);
            frmVisiionTest.ShowDialog(); Refresh();
        }
    }

}
