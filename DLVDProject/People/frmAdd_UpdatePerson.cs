using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLVDProject
{
    public partial class frmAdd_UpdatePerson : Form
    {
        enum enMode { Add, Update, };
        enMode Mode;
        clsPerson _Person = new clsPerson();
        int _PersonID = 0;
        public frmAdd_UpdatePerson(int PersonID)
        {
            InitializeComponent();

            ctrAdd_UpdatePerson.lbPersonID.Text = PersonID.ToString();
            _PersonID = PersonID;
            if (PersonID == -1)
            {
                ctrAdd_UpdatePerson.Mode = ctrAdd_UpdatePerson.enMode.Add;
                Mode = enMode.Add;
            }

            else
            {
                ctrAdd_UpdatePerson.Mode = ctrAdd_UpdatePerson.enMode.Update;
                Mode = enMode.Update;
            }
        }

        public delegate void DataBackEventHandler(object sender, int PersonID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        public void AssignmentDataToForm()
        {
            ctrAdd_UpdatePerson.tbFirstName.Text = _Person.FirstName;
            ctrAdd_UpdatePerson.tbSecondName.Text = _Person.SecondName;
            ctrAdd_UpdatePerson.tbThirdName.Text = _Person.ThirdName;
            ctrAdd_UpdatePerson.tbLastName.Text = _Person.LastName;
            ctrAdd_UpdatePerson.tbAddress.Text = _Person.Address;
            ctrAdd_UpdatePerson.tbEmail.Text = _Person.Email;
            ctrAdd_UpdatePerson.tbPhone.Text = _Person.Phone.ToString();
            ctrAdd_UpdatePerson.tbNationalNo.Text = _Person.NationalNo;
            ctrAdd_UpdatePerson.dtpDateOfBirth.Text = _Person.DateOfBirth.ToString();
            if (!string.IsNullOrEmpty(_Person.ImagePath) && File.Exists(_Person.ImagePath))
            {
                using (FileStream fs = new FileStream(_Person.ImagePath, FileMode.Open, FileAccess.Read))
                {
                    ctrAdd_UpdatePerson.IsThereSavedImage = true;

                    ctrAdd_UpdatePerson.pictureBox1.Image = Image.FromStream(fs);
                    ctrAdd_UpdatePerson._IsThePhotoExist = true;
                    ctrAdd_UpdatePerson.pictureBox1.ImageLocation = _Person.ImagePath; // optional, for tracking

                }
                ctrAdd_UpdatePerson.lbSetImage.Text = "Remove Photo";
            }
            else
                ctrAdd_UpdatePerson._IsThePhotoExist = false;
            //ctrAdd_UpdatePerson.cbCountries.Text = _Person.countireinfo.CountryName;
            ctrAdd_UpdatePerson.cbCountries.Text = clsCountries.Find(_Person.NationalityCountryID).CountryName;

            if (_Person.Gendor == 0) ctrAdd_UpdatePerson.rbMale.Checked = true;
            else if (_Person.Gendor == 1) ctrAdd_UpdatePerson.rbFemale.Checked = true;

        }
        private void AssignmentDataToObject()
        {
            if (!_HandlePersonImage())
                return;
            _Person.FirstName = ctrAdd_UpdatePerson.tbFirstName.Text;
            _Person.SecondName = ctrAdd_UpdatePerson.tbSecondName.Text;
            _Person.ThirdName = ctrAdd_UpdatePerson.tbThirdName.Text;
            _Person.LastName = ctrAdd_UpdatePerson.tbLastName.Text;
            _Person.Address = ctrAdd_UpdatePerson.tbAddress.Text;
            _Person.Email = ctrAdd_UpdatePerson.tbEmail.Text;
            if (ctrAdd_UpdatePerson.tbPhone.Text != "")
                _Person.Phone = Convert.ToInt32(ctrAdd_UpdatePerson.tbPhone.Text);
            _Person.NationalNo = ctrAdd_UpdatePerson.tbNationalNo.Text;

            if (ctrAdd_UpdatePerson.pictureBox1.ImageLocation != null)
                _Person.ImagePath = ctrAdd_UpdatePerson.pictureBox1.ImageLocation;
            else
                _Person.ImagePath = "";

            //if (ctrAdd_UpdatePerson.pictureBox1.ImageLocation != null)
            //{
            //    ctrAdd_UpdatePerson.IsTheFirstTime = true;
            //    ctrAdd_UpdatePerson.IsThereSavedImage = true;
            //    if (ctrAdd_UpdatePerson._IsTheImageWithoutSave) {
            //        File.Delete(ctrAdd_UpdatePerson._OldImagePath);
            //        ctrAdd_UpdatePerson._IsTheImageWithoutSave = false;
            //    File.Copy(ctrAdd_UpdatePerson._SourceFile, ctrAdd_UpdatePerson._DestinationPath, true);
            //    }
            //    _Person.ImagePath = ctrAdd_UpdatePerson._DestinationPath;
            //    ctrAdd_UpdatePerson.pictureBox1.ImageLocation =ctrAdd_UpdatePerson._DestinationPath;
            //    ctrAdd_UpdatePerson._IsThePhotoExist = true;
            //    ctrAdd_UpdatePerson._ImagePath = ctrAdd_UpdatePerson._DestinationPath;
            //}
            //else
            //{
            //    _Person.ImagePath = "";
            //}
            //if (!ctrAdd_UpdatePerson._IsThePhotoExist && ctrAdd_UpdatePerson._WantToDelete)
            //{
            //    File.Delete(ctrAdd_UpdatePerson._ImagePath);
            //}
            _Person.DateOfBirth = ctrAdd_UpdatePerson.dtpDateOfBirth.Value;
            _Person.NationalityCountryID = clsCountries.Find(ctrAdd_UpdatePerson.cbCountries.Text).CountryID;

            if (ctrAdd_UpdatePerson.rbMale.Checked) _Person.Gendor = 0;
            else if (ctrAdd_UpdatePerson.rbFemale.Checked) _Person.Gendor =1;
        }

        void _FillCountriesInComoboBox()
        {
            DataTable dataTable = clsCountries.GetData();
            foreach (DataRow row in dataTable.Rows)
            {
                ctrAdd_UpdatePerson.cbCountries.Items.Add(row["CountryName"]);
            }
        }
        void _LoadData()
        {
            ctrAdd_UpdatePerson.dtpDateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
            ctrAdd_UpdatePerson.dtpDateOfBirth.MinDate = DateTime.Today.AddYears(-100);

            _FillCountriesInComoboBox();
            if (Mode == enMode.Add)
            {
                ctrAdd_UpdatePerson.cbCountries.SelectedIndex = 168;
                ctrAdd_UpdatePerson.rbMale.Checked = true;

                lblTitle.Text = "Add New Person";
                _Person = new clsPerson();
                return;
            }
            // 
            _Person = clsPerson.Find(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show($"An error occurred:", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //this.Close();
                return;
            }
            lblTitle.Text = "Update New Person";

            AssignmentDataToForm();

        }
        private void Add_UpdatePerson_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        bool Check(string TextBoxText , string Missed)
        {
            if (TextBoxText == "")
            {
                MessageBox.Show("Please enter a "+Missed+" .", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            } return false;
        }
        bool NotCompleted()
        {
            if (Check(ctrAdd_UpdatePerson.tbFirstName.Text, "First Name")) return true;
            if (Check(ctrAdd_UpdatePerson.tbLastName.Text, "Last Name")) return true;
            if (Check(ctrAdd_UpdatePerson.tbNationalNo.Text, "National Number")) return true;
            if (Check(ctrAdd_UpdatePerson.tbPhone.Text, "Phone")) return true;

            return false;

        }
        bool IsErrorProviderAppear()
        {
            if (!string.IsNullOrEmpty(ctrAdd_UpdatePerson.errorProvider1.GetError(ctrAdd_UpdatePerson.tbEmail)) ||
                !string.IsNullOrEmpty(ctrAdd_UpdatePerson.errorProvider1.GetError(ctrAdd_UpdatePerson.tbNationalNo)))
            {
                MessageBox.Show("Please correct the errors in the form.");
                return true;
            }
            return false;

        }
        private void lbSave_Click(object sender, EventArgs e)
        {
            if (NotCompleted() || IsErrorProviderAppear()) { return; }

            AssignmentDataToObject();

            if (_Person.Save())
            {
                MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblTitle.Text = "Update New Person";
                Mode = enMode.Update;
                ctrAdd_UpdatePerson.lbPersonID.Text = _Person.PersonID.ToString();
                DataBack?.Invoke(this, _Person.PersonID);
            }
            else
                MessageBox.Show($"An error occurred:", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        bool _HandlePersonImage()
        {
            //_Person.ImagePath contains the old Image, we check if it changed then we copy the new image
            if (_Person.ImagePath != ctrAdd_UpdatePerson.pictureBox1.ImageLocation)
            {
                if (_Person.ImagePath != "" && _Person.ImagePath != null)
                {
                    //first we delete the old image from the folder in case there is any.

                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (IOException)
                    {
                        // We could not delete the file.
                        //log it later   
                    }
                }

                if (ctrAdd_UpdatePerson.pictureBox1.ImageLocation != null)
                {
                    //then we copy the new image to the image folder after we rename it
                    string SourceImageFile = ctrAdd_UpdatePerson.pictureBox1.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        ctrAdd_UpdatePerson.pictureBox1.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

            }
            return true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrAdd_UpdatePerson_Load(object sender, EventArgs e)
        {

        }
    }
}
