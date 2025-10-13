using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLVDProject
{
    public partial class frmVisionTest : Form
    {
        clsLocalDrivingLicenseApplications_View _ApplicationsView;
        clsPerson _Person;
        LocalDrivingLicenseApplications _LocalApplications;
        clsApplicationTypes _applicationtype;
        private clsTestAppointments _TestAppointment;
        int _TestAppointmentID;
        clsApplications _Application;
        private clsTestTypes.enTestType _TestTypeID = clsTestTypes.enTestType.VisionTest;

        public enum enCreationMode { FirstTimeSchedule = 0, RetakeTestSchedule = 1 };
        private enCreationMode _CreationMode = enCreationMode.FirstTimeSchedule;

        enum enMode { Add, Update, };
        enMode Mode;
        int _AppointmentID;
        clsTestAppointments _Appointments = new clsTestAppointments();
        public frmVisionTest(int AppointmentID, clsLocalDrivingLicenseApplications_View localView, clsPerson person,
            clsApplications application, clsApplicationTypes applictiontype, LocalDrivingLicenseApplications local
            , clsTestTypes.enTestType TestType, int TestAppointmentID =-1)
        {
            _TestAppointmentID = TestAppointmentID;
            _TestTypeID = TestType;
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
            dtpDate.Text = _Person.DateOfBirth.ToString();
            lbFees.Text = _Application.PaidFees.ToString();
            dtpDate.Text = DateTime.Now.ToString();
        }
        private bool _LoadTestAppointmentData()
        {
            _TestAppointment = clsTestAppointments.Find(_TestAppointmentID);
         
            if (_TestAppointment == null)
            {
                MessageBox.Show("Error: No Appointment with ID = " + _TestAppointmentID.ToString(),
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lbSave.Enabled = false;
                return false;
            }

            lbFees.Text = _TestAppointment.PaidFees.ToString();

            //we compare the current date with the appointment date to set the min date.
            if (DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate) < 0)
                dtpDate.MinDate = DateTime.Now;
            else
                dtpDate.MinDate = _TestAppointment.AppointmentDate;

            //dtpTestDate.Value = _TestAppointment.AppointmentDate;

            if (_TestAppointment.RetakeTestApplicationID == -1)
            {
                lbRetakeFees.Text = "0";
                lbRetakeKDAppID.Text = "N/A";
            }
            else
            {
                lbRetakeFees.Text = _TestAppointment.RetakeTestAppInfo.PaidFees.ToString();
                gbRetakeInfo.Enabled = true;
                label2.Text = "Schedule Retake Test";
                lbRetakeKDAppID.Text = _TestAppointment.RetakeTestApplicationID.ToString();

            }
            return true;
        }

        private void frmVisiionTest_Load(object sender, EventArgs e)
        {
            Refresh();
            if (_TestAppointmentID == -1)
                Mode = enMode.Add;
            else
                Mode = enMode.Update;

            if (_LocalApplications == null)
            {
                _Appointments = new clsTestAppointments();
                return;
            }
            
            if (_LocalApplications.DoesAttendTestType(_TestTypeID))

                _CreationMode = enCreationMode.RetakeTestSchedule;
            else
                _CreationMode = enCreationMode.FirstTimeSchedule;

            if (_CreationMode == enCreationMode.RetakeTestSchedule)
            {
                lbRetakeFees.Text = clsApplicationTypes.Find((int)clsApplications.enApplicationType.RetakeTest).ApplicationFees.ToString();
                gbRetakeInfo.Enabled = true;
                label2.Text = "Schedule Retake Test";
                lbRetakeKDAppID.Text = "0";
            }
            else
            {
                gbRetakeInfo.Enabled = false;
                label2.Text = "Schedule Test";
                lbRetakeFees.Text = "0";
                lbRetakeKDAppID.Text = "N/A";
            }
            lbTrial.Text = _LocalApplications.TotalTrialsPerTest(_TestTypeID).ToString();

            if (Mode == enMode.Add)
            {
                lbRetakeKDAppID.Text = "N/A";

                _TestAppointment = new clsTestAppointments();
            }

            else
            {

                if (!_LoadTestAppointmentData())
                    return;
            }
            lbRetakeTotalFees.Text = (Convert.ToSingle(lbFees.Text) + Convert.ToSingle(lbRetakeFees.Text)).ToString();


            if (!_HandleActiveTestAppointmentConstraint())
                return;

            if (!_HandleAppointmentLockedConstraint())
                return;

            if (!_HandlePrviousTestConstraint())
                return;

            //_Appointments = clsTestAppointments.Find(_AppointmentID);
            //if ( _Appointments == null) this.Close();
            //dtpDate.Text = _Application.ApplicationDate.ToString();
            //lbRetakeTotalFees.Text = (Convert.ToInt32(lbFees.Text) + Convert.ToInt32(lbRetakeFees.Text)).ToString();



        }


        private bool _HandleAppointmentLockedConstraint()
        {
            //if appointment is locked that means the person already sat for this test
            //we cannot update locked appointment
            if (_TestAppointment.IsLocked)
            {
                lblUserMessage.Visible = true;
                lblUserMessage.Text = "Person already sat for the test, appointment loacked.";
                dtpDate.Enabled = false;
                lbSave.Enabled = false;
                return false;

            }
            else
                lblUserMessage.Visible = false;

            return true;
        }
        private bool _HandlePrviousTestConstraint()
        {
            //we need to make sure that this person passed the prvious required test before apply to the new test.
            //person cannno apply for written test unless s/he passes the vision test.
            //person cannot apply for street test unless s/he passes the written test.

            switch (_TestTypeID)
            {
                case clsTestTypes.enTestType.VisionTest:
                    //in this case no required prvious test to pass.
                    lblUserMessage.Visible = false;

                    return true;

                case clsTestTypes.enTestType.WrittenTest:
                    //Written Test, you cannot sechdule it before person passes the vision test.
                    //we check if pass visiontest 1.
                    if (!_LocalApplications.DoesPassTestType(clsTestTypes.enTestType.VisionTest))
                    {
                        lblUserMessage.Text = "Cannot Sechule, Vision Test should be passed first";
                        lblUserMessage.Visible = true;
                        lbSave.Enabled = false;
                        dtpDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        lbSave.Enabled = true;
                        dtpDate.Enabled = true;
                    }


                    return true;

                case clsTestTypes.enTestType.StreetTest:

                    //Street Test, you cannot sechdule it before person passes the written test.
                    //we check if pass Written 2.
                    if (!_LocalApplications.DoesPassTestType(clsTestTypes.enTestType.WrittenTest))
                    {
                        lblUserMessage.Text = "Cannot Sechule, Written Test should be passed first";
                        lblUserMessage.Visible = true;
                        lbSave.Enabled = false;
                        dtpDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        lbSave.Enabled = true;
                        dtpDate.Enabled = true;
                    }


                    return true;

            }
            return true;

        }
        private bool _HandleActiveTestAppointmentConstraint()
        {
            if (Mode == enMode.Add && LocalDrivingLicenseApplications.IsThereAnActiveScheduledTest(_LocalApplications.LocalDrivingLicenseApplicationID, _TestTypeID))
            {
                lblUserMessage.Text = "Person Already have an active appointment for this test";
                lbSave.Enabled = false;
                dtpDate.Enabled = false;
                return false;
            }

            return true;
        }

        private bool  _HandleRetakeApplication()
        {
            //this will decide to create a seperate application for retake test or not.
            // and will create it if needed , then it will linkit to the appoinment.
            if (Mode == enMode.Add && _CreationMode == enCreationMode.RetakeTestSchedule)
            {
                //incase the mode is add new and creation mode is retake test we should create a seperate application for it.
                //then we linke it with the appointment.

                //First Create Applicaiton 
                clsApplications Application = new clsApplications();

                Application.ApplicantPersonID = _LocalApplications.ApplicantPersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationTypeID = (int)clsApplications.enApplicationType.RetakeTest;
                Application.ApplicationStatus = clsApplications.enApplicationStatus.Completed;
                Application.LastStatusDate = DateTime.Now;
                Application.PaidFees =(int) clsApplicationTypes.Find((int)clsApplications.enApplicationType.RetakeTest).ApplicationFees;
                Application.CreatedByUserID = clsGlobalClass.users.UserID;
                

                if (!Application.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = -1;
                    MessageBox.Show("Faild to Create application", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                _TestAppointment.RetakeTestApplicationID = Application.ApplicationID;

            }
            return true;
        }


        private void lbSave_Click(object sender, EventArgs e)
        {

            if (!_HandleRetakeApplication())
                return;
            _Appointments.TestTypeID = (int)_TestTypeID;
            _Appointments.LocalDrivingLicenseApplicationID = Convert.ToInt32(lbDLAppID.Text);
            _Appointments.AppointmentDate = DateTime.Now;
            _Appointments.PaidFees = (int)Convert.ToInt32(lbFees.Text);
            _Appointments.CreatedByUserID = clsGlobalClass.users.UserID;
            _Appointments.IsLocked = false;
            _Appointments.AppointmentDate = Convert.ToDateTime(dtpDate.Text);
            
            if (_Appointments.Save())
            {
                Mode = enMode.Update;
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
