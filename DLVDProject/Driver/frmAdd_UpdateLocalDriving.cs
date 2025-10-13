using DVLD_Buisness;
using DVLDBusinessLayer;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;   
using System.Windows.Forms;

namespace DLVDProject
{
    public partial class frmAdd_UpdateLocalDriving : Form
    {

        enum enMode { Add, Update, };
        enMode Mode;
        //clsUsers _User = new clsUsers();
        clsPerson _Person;
        int _PersonID;

        //int _LocalDrivingID;
        clsApplications _Applications = new clsApplications(); 
        LocalDrivingLicenseApplications _localDriving = new LocalDrivingLicenseApplications();
        private int _SelectedPersonID = -1;

        public event Action<int> OnPersonSelected;

        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected;
            if (handler != null)
            {
                handler(PersonID); // Raise the event with the parameter
            }
        }

        int _LocalDrivingID = 0;
        public frmAdd_UpdateLocalDriving(int DrivingID)
        {
            InitializeComponent();
            tbAppInfo.Enabled = false;

            _LocalDrivingID = DrivingID;
            if (DrivingID == -1)
            {
                Mode = enMode.Add;
                cbLicenseClass.SelectedIndex = 0;
            }

            else
            {
                Mode = enMode.Update;
                DrivingID = _LocalDrivingID;
            }

        }

        public frmAdd_UpdateLocalDriving()
        {
            InitializeComponent();
        }


        private void lbSave_Click(object sender, EventArgs e)
        {
            if (mtbFiltertextDriving.Text == "")
            {
                MessageBox.Show($"Please choose a person", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int LicenseClassID = clsLicenseClasses.Find(cbLicenseClass.Text).LicenseClassID;
            int ActiveApplicationID = clsApplications.GetActiveApplicationIDForLicenseClass(_SelectedPersonID, clsApplications.enApplicationType.NewDrivingLicense, LicenseClassID);
            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have an active application for the selected class with id=" + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;
            }
            if (clsLicense.IsLicenseExistByPersonID(ctrShowDetails.PersonID, LicenseClassID))
            {
                MessageBox.Show("Person already have a license with the same applied driving class, Choose diffrent driving class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _localDriving.ApplicantPersonID = ctrShowDetails.PersonID; 
            _localDriving.ApplicationDate = DateTime.Now;
            _localDriving.ApplicationTypeID = 1;
            _localDriving.ApplicationStatus = clsApplications.enApplicationStatus.New;
            _localDriving.LastStatusDate = DateTime.Now;
            _localDriving.PaidFees = Convert.ToInt32(lbApplicationFees.Text);
            _localDriving.CreatedByUserID = clsGlobalClass.users.UserID;
            _localDriving.LicenseClassID = LicenseClassID;

            //AssignmentDataToObject();

            if (_localDriving.Save())
            {
                MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
               lbTiltle.Text =  "Update Local Driving license";
                lblLocalDrivingLicebseApplicationID.Text = _localDriving.LocalDrivingLicenseApplicationID.ToString();
                Mode = enMode.Update;
                //Refresh();
            }
            else
                MessageBox.Show($"An error occurred:", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        void Clear()
        {
            _Person = null;
            ctrShowDetails.lbPersonID.Text = "N/A";
            ctrShowDetails.lbName.Text = "N/A";
            ctrShowDetails.lbEmail.Text = "N/A";
            ctrShowDetails.lbNationalNo.Text = "N/A";
            ctrShowDetails.lbAddress.Text = "N/A";
            ctrShowDetails.lbCountry.Text = "N/A";
            ctrShowDetails.lbGendor.Text = "N/A";
            ctrShowDetails.lbPhone.Text = "N/A";
            ctrShowDetails.lbDateOfBirth.Text = "N/A";
            _SelectedPersonID = -1;
            // Reset profile picture
            ctrShowDetails.pictureBox1.Image = Properties.Resources.person_boy1; // or use a generic avatar
        }

        private void mtbFiltertextDriving_TextChanged(object sender, EventArgs e)
        {
            if (mtbFiltertextDriving.Text == "")
            {
                Clear();
                return;
            }
            if (cbfiltr1.Text == "PersonID")
            {
                if (clsPerson.IsPersonExist(Convert.ToInt32(mtbFiltertextDriving.Text)))
                {
                    ctrShowDetails.LoadData(_PersonID = Convert.ToInt32(mtbFiltertextDriving.Text));
                    _SelectedPersonID = _PersonID;
                }

                else Clear();
            }
            else
            {
                if (clsPerson.IsPersonExist(mtbFiltertextDriving.Text))
                {
                    ctrShowDetails.LoadData(_PersonID = Convert.ToInt32(mtbFiltertextDriving.Text));
                    _SelectedPersonID = clsPerson.Find(_PersonID).PersonID;
                }
                else Clear();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

/*
        private void cbLicenseClass_TextChanged(object sender, EventArgs e)
        {
            lbApplicationFees.Text = clsLicenseClasses.GetClassFees(cbLicenseClass.SelectedIndex + 1).ToString(); // it should be clsclass.find().ApplicationFees;

        }*/

        private void mtbFiltertextDriving_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbfiltr1.Text != "PersonID") return;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // ❌ Block the key press
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmAdd_UpdatePerson add_UpdatePerson = new frmAdd_UpdatePerson(-1);
            add_UpdatePerson.DataBack += DataBack;
            add_UpdatePerson.ShowDialog();
        }
        void DataBack(object sender, int PersonID)
        {
            ctrShowDetails.LoadData(PersonID);
            mtbFiltertextDriving.Text = PersonID.ToString();
            _SelectedPersonID = PersonID;
        }
        private void bnNext_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.Update)
            {
                lbSave.Enabled = true;
                tbAppInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tbAppInfo"];
                return;
            }

            if (ctrShowDetails.PersonID != -1)
            {

                lbSave.Enabled = true;
                tbAppInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tbAppInfo"];
            }

            else
            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void _FillLicenseClassesInComoboBox()
        {
            DataTable dtLicenseClasses = clsLicenseClasses.GetAllLicenseClasses();

            foreach (DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }
        }
        private void _ResetDefualtValues()
        {
            _FillLicenseClassesInComoboBox();
            //this will initialize the reset the defaule values

            cbfiltr1.SelectedIndex = 1;
            if (Mode == enMode.Add)
            {

                lbTiltle.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _localDriving = new LocalDrivingLicenseApplications();
                //ctrlPersonCardWithFilter1.FilterFocus();
                mtbFiltertextDriving.Focus();
                tbAppInfo.Enabled = false;

                cbLicenseClass.SelectedIndex = 2;
                lbApplicationFees.Text = clsApplicationTypes.Find((int)clsApplications.enApplicationType.NewDrivingLicense).ApplicationFees.ToString();
                lbApplicationDate.Text = DateTime.Now.ToShortDateString();
                lbCreatedBy.Text = clsGlobalClass.users.UserName;
            }
            else
            {
                lbTiltle.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                tbAppInfo.Enabled = true;
                lbSave.Enabled = true;


            }

        }
        void LoadDataToForm()
        {
            mtbFiltertextDriving.Enabled = false;

            lbApplicationFees.Text = clsApplicationTypes.Find((int)clsApplications.enApplicationType.NewDrivingLicense).ApplicationFees.ToString();
            _localDriving = LocalDrivingLicenseApplications.Find(_LocalDrivingID);
            if (_localDriving == null)
            {
                MessageBox.Show("No Application with ID = " + _LocalDrivingID, "Application Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

           
            ctrShowDetails.LoadData(_localDriving.ApplicantPersonID);
            lblLocalDrivingLicebseApplicationID.Text = _localDriving.LocalDrivingLicenseApplicationID.ToString();
            lbApplicationDate.Text = _localDriving.ApplicationDate.ToString();
            lbCreatedBy.Text = clsGlobalClass.users.UserName;
            cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(clsLicenseClasses.Find(_localDriving.LicenseClassID).ClassName);
            lbApplicationFees.Text = _localDriving.PaidFees.ToString();
            lbCreatedBy.Text = clsUsers.Find(_localDriving.CreatedByUserID).UserName;
            mtbFiltertextDriving.Text = clsGlobalClass.users.Person.PersonID.ToString   ();
            _SelectedPersonID = -1;

        }
        private void frmAdd_UpdateLocalDriving_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            if (Mode == enMode.Add) return;
            LoadDataToForm();
        }

        private void mtbFiltertextDriving_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}