using DVLDBusinessLayer;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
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
        clsUsers _User = new clsUsers();
        clsPerson _Person;
        clsApplications _Applications = new clsApplications();
        LocalDrivingLicenseApplications _localDriving = new LocalDrivingLicenseApplications();

        int _DrivingID = 0;
        public frmAdd_UpdateLocalDriving(int DrivingID)
        {
            InitializeComponent();
            _DrivingID = DrivingID;
            if (DrivingID == -1)
            {
                Mode = enMode.Add;
                cbLicenseClass.SelectedIndex = 0;
            }

            else
            {
                Mode = enMode.Update;
            }
         
        }

        public frmAdd_UpdateLocalDriving()
        {
            InitializeComponent();
        }
        void AssignValues()
        {
            if (_Person == null)
            {
                Clear(); return;

            }
            //                Clear();

            ctrShowDetails.lbPersonID.Text = _Person.PersonID.ToString();
            ctrShowDetails.lbName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;
            ctrShowDetails.lbEmail.Text = _Person.Email;
            ctrShowDetails.lbNationalNo.Text = _Person.NationalNo;
            ctrShowDetails.lbAddress.Text = _Person.Address;
            ctrShowDetails.lbCountry.Text = clsCountries.Find(_Person.NationalityCountryID).CountryName;
            ctrShowDetails.lbGendor.Text = _Person.Gendor;
            if (ctrShowDetails.lbGendor.Text == "Male")
                ctrShowDetails.pbGendor.Image = Properties.Resources.patient_boy;
            else if (ctrShowDetails.lbGendor.Text == "Female")
                ctrShowDetails.pbGendor.Image = Properties.Resources.user_female;

            ctrShowDetails.lbNationalNo.Text = _Person.NationalNo;
            ctrShowDetails.lbPhone.Text = _Person.Phone.ToString();
            ctrShowDetails.lbDateOfBirth.Text = _Person.DateOfBirth.ToString();
            if (_Person.ImagePath != "") { ctrShowDetails.pictureBox1.Load(_Person.ImagePath); }
            else
            {
                if (ctrShowDetails.lbGendor.Text == "Male")
                    ctrShowDetails.pictureBox1.Image = Properties.Resources.patient_boy;
                else if (ctrShowDetails.lbGendor.Text == "Female")
                    ctrShowDetails.pictureBox1.Image = Properties.Resources.person_girl;

            }

        }
        void Clear()
        {
            _Person = null;

            // Set default "N/A" text
            ctrShowDetails.lbPersonID.Text = "N/A";
            ctrShowDetails.lbName.Text = "N/A";
            ctrShowDetails.lbEmail.Text = "N/A";
            ctrShowDetails.lbNationalNo.Text = "N/A";
            ctrShowDetails.lbAddress.Text = "N/A";
            ctrShowDetails.lbCountry.Text = "N/A";
            ctrShowDetails.lbGendor.Text = "N/A";
            ctrShowDetails.lbPhone.Text = "N/A";
            ctrShowDetails.lbDateOfBirth.Text = "N/A";

            // Reset profile picture
            ctrShowDetails.pictureBox1.Image = Properties.Resources.person_boy1; // or use a generic avatar
        }
        void AssignmentDataToForm()
        {
            ctrShowDetails.lbPersonID.Text = _Person.PersonID.ToString();
            mtbFiltertext.Text = _Person.PersonID.ToString();
            ctrShowDetails.lbName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;
            ctrShowDetails.lbEmail.Text = _Person.Email;
            ctrShowDetails.lbNationalNo.Text = _Person.NationalNo;
            ctrShowDetails.lbAddress.Text = _Person.Address;
            ctrShowDetails.lbCountry.Text = clsCountries.Find(_Person.NationalityCountryID).CountryName;
            ctrShowDetails.lbGendor.Text = _Person.Gendor;

            if (ctrShowDetails.lbGendor.Text == "Male")
                ctrShowDetails.pbGendor.Image = Properties.Resources.patient_boy;
            else if (ctrShowDetails.lbGendor.Text == "Female")
                ctrShowDetails.pbGendor.Image = Properties.Resources.user_female;

            ctrShowDetails.lbNationalNo.Text = _Person.NationalNo;
            ctrShowDetails.lbPhone.Text = _Person.Phone.ToString();
            ctrShowDetails.lbDateOfBirth.Text = _Person.DateOfBirth.ToString();

            if (_Person.ImagePath != "")
            {
                ctrShowDetails.pictureBox1.Load(_Person.ImagePath);
            }
            else
            {
                if (ctrShowDetails.lbGendor.Text == "Male")
                    ctrShowDetails.pictureBox1.Image = Properties.Resources.patient_boy;
                else if (ctrShowDetails.lbGendor.Text == "Female")
                    ctrShowDetails.pictureBox1.Image = Properties.Resources.person_girl;
            }

            /*
            cbLicenseClass.Text = _User.UserName;
            mtbPassword.Text = _User.Password;
            mtbConfermPassword.Text = _User.Password;
            lbApplicationID.Text = _User.UserID.ToString();
            cbIsActive.Checked = _User.IsActive;
            */
        }
        private void frmAdd_UpdateLocalDriving_Load(object sender, EventArgs e)
        {

            cbfiltr1.SelectedIndex = 0;
            lbApplicationDate.Text = DateTime.Now.ToString();
            lbCreatedBy.Text = clsGlobalClass.users.UserName;
            lbApplicationFees.Text = clsLicenseClasses.GetClassFees(cbLicenseClass.SelectedIndex + 1).ToString(); // it should be clsclass.find().ApplicationFees;
            if (Mode == enMode.Add)
            {
              /*  lbTiltle.Text = "Add New User";
                _Person = new clsPerson();
              */
//            lbApplicationFees.Text = clsApplicationTypes.Find(1).ApplicationFees.ToString();
                return;
            }
            //_User = clsUsers.Find(Convert.ToInt32(_UserID));
          /* 
            if (_User == null)
            {
                MessageBox.Show($"An error occurred:", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
           * _Person = _User.Person;
            lbTiltle.Text = "Update User";
            mtbFiltertext.ReadOnly = true;
            btnAddUser.Enabled = false;*/
            AssignmentDataToForm();


            
        }

        private void tpLoginInfo_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
        private void AssignmentDataToObject()
        {
            _Applications.ApplicationDate = Convert.ToDateTime(lbApplicationDate.Text);
            _Applications.PaidFees = Convert.ToInt32(lbApplicationFees.Text);
            _Applications.CreatedByUserID = clsGlobalClass.users.UserID;
            _Applications.ApplicationTypeID = cbLicenseClass.SelectedIndex+1;
            _Applications.ApplicantPersonID = _Person.PersonID;

            _Applications.ApplicationStatus = 1;
            _Applications.LastStatusDate = DateTime.Now;

            _localDriving.LicenseClassID = Convert.ToInt32(cbLicenseClass.SelectedIndex+1);



        }
       /* int tempid;
        public bool HasOldLicense()
        {
            if
        }*/

        private void lbSave_Click(object sender, EventArgs e)
        {
            if (mtbFiltertextDriving.Text == "")
            {
                MessageBox.Show($"Please choose a person", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           // if()

            clsApplications application = clsApplications.Find(Convert.ToInt32(mtbFiltertextDriving.Text), Convert.ToInt32(cbLicenseClass.SelectedIndex) + 1);
            LocalDrivingLicenseApplications localDr;
            if (application != null) 
            localDr = LocalDrivingLicenseApplications.Find(application.ApplicationID);
            else return;
            if (localDr != null)
            {
                //                if(LocalDrivingLicenseApplications.)
                MessageBox.Show($"Choose license class ,the selected person has already an active class for the selected class" +
                    "with id " + application.ApplicationID,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            AssignmentDataToObject();
            if (!_Applications.Save()) 
                MessageBox.Show($"An error occurred:", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _localDriving.ApplicationID = _Applications.ApplicationID;
            if (_localDriving.Save())
            {
                MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //lblTitle.Text = "Update New Person";
                Mode = enMode.Update;
               // ctrShowDetails.lbPersonID.Text = _Person.PersonID.ToString();
            }
            else
                MessageBox.Show($"An error occurred:", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        } 
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void cbfiltr1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (mtbFiltertext.Text == "")
            {
                Clear();
                return;
            }
            if (cbFilter.Text == "PersonID")
            {
                _Person = clsPerson.Find(Convert.ToInt32(mtbFiltertext.Text));
                AssignValues();
            }
            else
            {
                _Person = clsPerson.Find(mtbFiltertext.Text.ToString());
                AssignValues();
            }
        }

        private void mtbFiltertextDriving_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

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
                _Person = clsPerson.Find(Convert.ToInt32(mtbFiltertextDriving.Text));
                AssignValues();
            }
            else
            {
                _Person = clsPerson.Find(mtbFiltertextDriving.Text.ToString());
                AssignValues();
            }
        }

        private void cbLicenseClass_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbApplicationFees_Click(object sender, EventArgs e)
        {

        }

        private void cbLicenseClass_TextChanged(object sender, EventArgs e)
        {
            lbApplicationFees.Text = clsLicenseClasses.GetClassFees(cbLicenseClass.SelectedIndex + 1).ToString(); // it should be clsclass.find().ApplicationFees;

        }
    }
}
