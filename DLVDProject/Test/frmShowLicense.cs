using DLVDProject;
using DVLD_Buisness;
using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace DLVDProject.Tests
{
    public partial class frmShowLicense : Form
    {
        clsLocalDrivingLicenseApplications_View _ApplicationsView;
        clsPerson _Person;
        LocalDrivingLicenseApplications _LocalApplications;
        clsApplicationTypes _applicationtype;
        clsApplications _Application;
        clsLicense _License;
        int _LicenseID;

        int _LDLApplicationID;
        public frmShowLicense(int ID)
        {
            _LicenseID = ID;
            InitializeComponent();
        }


        void AssignValuesToVisionTestControl()
        {
/*
            //_LicenseID = LicenseID;
            _License = clsLicense.Find(_LicenseID);
            if (_License == null)
            {
                MessageBox.Show("Could not find License ID = " + _LicenseID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }
*/
         /*   lblLicenseID.Text = _License.LicenseID.ToString();
            lblIsActive.Text = _License.IsActive ? "Yes" : "No";
            lblIsDetained.Text = _License.IsDetained ? "Yes" : "No";
            lblClass.Text = _License.LicenseClassIfo.ClassName;
            lblFullName.Text = _License.DriverInfo.PersonInfo.FirstName + " " + _License.DriverInfo.PersonInfo.SecondName;
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            lblGendor.Text = _License.DriverInfo.PersonInfo.Gendor == 0 ? "Male" : "Female";
            lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToString();

            lblDriverID.Text = _License.DriverID.ToString();
            lblIssueDate.Text = _License.IssueDate.ToString();
            lblExpirationDate.Text = _License.ExpirationDate.ToString();
            lblIssueReason.Text = _License.IssueReasonText;
            lblNotes.Text = _License.Notes == "" ? "No Notes" : _License.Notes;

*/
        }

        private void frmIssue_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfo1.LoadInfo(_LicenseID);
        }

        private void lbSave_Click(object sender, EventArgs e)
        {

        }
    }
}
 