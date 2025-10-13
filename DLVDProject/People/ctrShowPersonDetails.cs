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
    public partial class ctrShowPersonDetails : UserControl
    {
        public ctrShowPersonDetails()
        {
            InitializeComponent();
        }
        private clsPerson _Person;

        private int _PersonID = -1;

        public int PersonID
        {
            get { return _PersonID; }// Convert.ToInt32(lbPersonID.Text); ; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return _Person; }
        }



        private void ctrShowDetails_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        public void LoadData(string NationalNumber , bool IsmtbFiltertext = false)
        {
            _Person = clsPerson.Find(NationalNumber);
            if (_Person == null)
            {
                ResetPersonInfo();
                if(!IsmtbFiltertext) 
                MessageBox.Show("No Person with NationalNo = " + NationalNumber.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            lbPersonID.Text = _Person.PersonID.ToString();
            lbName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;
            lbEmail.Text = _Person.Email;
            _PersonID = _Person.PersonID;
            lbNationalNo.Text = _Person.NationalNo;
            lbAddress.Text = _Person.Address;
            lbCountry.Text = clsCountries.Find(_Person.NationalityCountryID).CountryName;

            // Convert Gendor to readable text
            string genderText = _Person.Gendor == 0 ? "Male" :
                                _Person.Gendor == 1 ? "Female" : "Unknown";
            lbGendor.Text = genderText;

            // Set gender icon
            if (genderText == "Male")
                pbGendor.Image = Properties.Resources.patient_boy;
            else if (genderText == "Female")
                pbGendor.Image = Properties.Resources.user_female;

            lbPhone.Text = _Person.Phone.ToString();
            lbDateOfBirth.Text = _Person.DateOfBirth.ToString();

            // Load image or fallback to gender-based default
            if (!string.IsNullOrEmpty(_Person.ImagePath))
            {
                pictureBox1.Load(_Person.ImagePath);
            }
            else
            {
                pictureBox1.Image = genderText == "Male"
                    ? Properties.Resources.patient_boy
                    : Properties.Resources.person_girl;
            }
        }

        public void LoadData(int LocPersonID, bool IsmtbFiltertext = false)
        {
            _Person = clsPerson.Find(LocPersonID);
            if (_Person == null)
            {
                ResetPersonInfo();
                if (!IsmtbFiltertext) 
                MessageBox.Show("No Person with PersonID = " + LocPersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
           
            }
            lbPersonID.Text = _Person.PersonID.ToString();
            lbName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;
            lbEmail.Text = _Person.Email;
            _PersonID = _Person.PersonID;
            lbNationalNo.Text = _Person.NationalNo;
            lbAddress.Text = _Person.Address;
            lbCountry.Text = clsCountries.Find(_Person.NationalityCountryID).CountryName;

            // Convert Gendor to readable text
            string genderText = _Person.Gendor == 0 ? "Male" :
                                _Person.Gendor == 1 ? "Female" : "Unknown";
            lbGendor.Text = genderText;

            // Set gender icon
            if (genderText == "Male")
                pbGendor.Image = Properties.Resources.patient_boy;
            else if (genderText == "Female")
                pbGendor.Image = Properties.Resources.user_female;

            lbPhone.Text = _Person.Phone.ToString();
            lbDateOfBirth.Text = _Person.DateOfBirth.ToString();

            // Load image or fallback to gender-based default
            if (!string.IsNullOrEmpty(_Person.ImagePath))
            {
                pictureBox1.Load(_Person.ImagePath);
            }
            else
            {
                pictureBox1.Image = genderText == "Male"
                    ? Properties.Resources.patient_boy
                    : Properties.Resources.person_girl;
            }
        }
        void ResetPersonInfo()
        {
            // Clear text fields
            lbPersonID.Text = string.Empty;
            lbName.Text = string.Empty;
            lbEmail.Text = string.Empty;
            lbNationalNo.Text = string.Empty;
            lbAddress.Text = string.Empty;
            lbCountry.Text = string.Empty;
            lbGendor.Text = string.Empty;
            lbPhone.Text = string.Empty;
            lbDateOfBirth.Text = string.Empty;

            // Reset gender image
            pbGendor.Image = null;

            // Reset profile picture
            pictureBox1.Image = null;
            pictureBox1.ImageLocation = null;

            // Clear user credentials
            //mtbUserName.Text = "";
            //mtbPassword.Text = string.Empty;
            //mtbConfermPassword.Text = string.Empty;
            //lbUserID.Text = string.Empty;
            //cbIsActive.Checked = false;

            //// Optional: reset filter box
            //mtbFiltertext.Text = string.Empty;
        }

      /*  private void lbEditPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lbPersonID.Text == "N/A") return;
         *//*   frmAdd_UpdatePerson frmAdd_UpdatePerson = new frmAdd_UpdatePerson(Convert.ToInt32(lbPersonID.Text));
            frmAdd_UpdatePerson.ShowDialog();*//*
        }
*/
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lbEditPerson_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lbPersonID.Text == "N/A")
            { 
                MessageBox.Show("No Person Selected ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 

            }

            frmAdd_UpdatePerson frmAdd_UpdatePerson = new frmAdd_UpdatePerson(Convert.ToInt32(lbPersonID.Text));
            frmAdd_UpdatePerson.ShowDialog();

            LoadData(_PersonID);
        }

        private void lbPersonID_Click(object sender, EventArgs e)
        {

        }
    }
}
