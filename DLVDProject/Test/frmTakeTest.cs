using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLVDProject.Tests
{
    public partial class frmTakeTestVision : Form
    {

        clsLocalDrivingLicenseApplications_View _ApplicationsView;
        clsPerson _Person;
        LocalDrivingLicenseApplications _LocalApplications;
        clsApplicationTypes _applicationtype;
        clsApplications _Application;

        clsTestAppointments _Appointments;

        int _AppointmentID;
        public frmTakeTestVision(int id,clsLocalDrivingLicenseApplications_View localView, clsPerson person,
            clsApplications application, clsApplicationTypes applictiontype, LocalDrivingLicenseApplications local)
        {
            InitializeComponent();
            _AppointmentID = id;
            _Person = person;
            _LocalApplications = local;
            _ApplicationsView = localView;
            _Application = application;
            _applicationtype = applictiontype;

            dtpDateOfBirth.Text = DateTime.Now.ToString();

        }

        private void lbSave_Click(object sender, EventArgs e)
        
        {

            clsTestAppointments testApp = clsTestAppointments.Find(_AppointmentID);
            if (testApp != null) testApp.IsLocked = true;

            clsTest test = new clsTest();

            test.TestAppointmentID = _AppointmentID;
            if (rbPass.Checked) test.TestResult = true;
            if (rbFail.Checked) test.TestResult = false;
            test.CreatedByUserID = clsGlobalClass.users.UserID;
            test.Notes = lbNote.Text;
            
            if (!rbFail.Checked)
            {
                if (MessageBox.Show("Are you sure you want to save? After saving, you cannot change the result (pass/failed).","Warning",MessageBoxButtons.YesNo,MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (test.Save()/*&& testApp.Save()*/)
                    {

                        MessageBox.Show("Reuslt save Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to save the Appointment test. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    return;
                }
            }
            else if (test.Save() /*&& testApp.Save()*/)
            {

                MessageBox.Show("Reuslt save Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to save the Appointment test. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            //gbRetakeInfo.Enabled = false;
            lbDLAppID.Text = _LocalApplications.LocalDrivingLicenseApplicationID.ToString();
            lbDClass.Text = _ApplicationsView.ClassName.ToString();
            lbName.Text = _Person.FirstName.ToString() + _Person.LastName.ToString();
            dtpDateOfBirth.Text = _Person.DateOfBirth.ToString();
            lbFees.Text = _Application.PaidFees.ToString();
        }

        private void rbFail_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dtpDateOfBirth_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
