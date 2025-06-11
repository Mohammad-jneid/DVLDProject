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

namespace DLVDProject
{
    public partial class frmVisiionTest : Form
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
        public frmVisiionTest(int AppointmentID, clsLocalDrivingLicenseApplications_View localView, clsPerson person,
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
        void Refresh()
        {
            gbRetakeInfo.Enabled = false;
            lbDLAppID.Text = _LocalApplications.LocalDrivingLicenseApplicationID.ToString();
            lbDClass.Text =_ApplicationsView.ClassName.ToString();  
            lbName.Text = _Person.FirstName.ToString() + _Person.LastName.ToString();
            dtpDateOfBirth.Text = _Person.DateOfBirth.ToString();
            lbFees.Text = _Application.PaidFees.ToString();
            dtpDateOfBirth.Text = DateTime.Now.ToString();
        }
        private void frmVisiionTest_Load(object sender, EventArgs e)
        {
           /* if(_ApplicationsView.PassedTestCount >= 1)
            {
                MessageBox.Show("this person has already passed this test .", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }*/
       //    if()

            Refresh();
            if (Mode == enMode.Add)
            {
                _Appointments = new clsTestAppointments();
                return;
            }

            _Appointments = clsTestAppointments.Find(_AppointmentID);
            if ( _Appointments == null) this.Close();
            dtpDateOfBirth.Text = _Application.ApplicationDate.ToString();
            lbRetakeTotalFees.Text = (Convert.ToInt32(lbFees.Text) + Convert.ToInt32(lbRetakeFees.Text)).ToString();
        }

        void AssignValuesToObject()
        {
            //_Appointments ;
            _Appointments.TestTypeID = 1;
            _Appointments.LocalDrivingLicenseApplicationID = Convert.ToInt32(lbDLAppID.Text);    
            _Appointments.AppointmentDate = DateTime.Now;
            _Appointments.PaidFees = Convert.ToInt32(lbFees.Text);
            _Appointments.CreatedByUserID = clsGlobalClass.users.UserID;
            _Appointments.IsLocked = false;
            _Appointments.AppointmentDate = Convert.ToDateTime( dtpDateOfBirth.Text);
          //  _Appointments.pass
        }


        private void lbSave_Click(object sender, EventArgs e)
        {
            AssignValuesToObject();
           // clsTestAppointments testapp = clsTestAppointments.Find();
           
            if (_Appointments.Save())
            {
                MessageBox.Show("Application Type saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to save the Appointment test. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void gbRetakeInfo_Enter(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
