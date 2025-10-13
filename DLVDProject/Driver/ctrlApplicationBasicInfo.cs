//using DVLD.Classes;
//using DVLD.People;
//using DVLD.Properties;
using DLVDProject;
using DVLD_Buisness;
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

namespace DVLD.Controls.ApplicationControls
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {

        private clsApplications _Application;

        private int _ApplicationID = -1;

        public int ApplicationID
        {
            get { return _ApplicationID; }
        }

        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
  
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        public void LoadApplicationInfo(int ApplicationID)
        {
            _Application = clsApplications.Find(ApplicationID);
            if (_Application == null)
            {
                ResetApplicationInfo();
                MessageBox.Show("No Application with ApplicationID = " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                _FillApplicationInfo();
        }

        private void _FillApplicationInfo()
        {
            _ApplicationID = _Application.ApplicationID;
            lblApplicationID.Text = _Application.ApplicationID.ToString();
            //lblStatus.Text = _Application.StatusText;
            lblType.Text = _Application.ApplicationTypeInfo.ApplicationTypeTitle;
            lblFees.Text = _Application.PaidFees.ToString();
            //lblApplicant.Text = _Application.ApplicantFullName;
            lblDate.Text =  _Application.ApplicationDate.ToString();
            lblStatusDate.Text = _Application.LastStatusDate.ToString();
            lblCreatedByUser.Text = clsUsers.Find( _Application.CreatedByUserID).UserName;
        }

        public void ResetApplicationInfo()
        {
            _ApplicationID = -1;

            lblApplicationID.Text = "[????]";
            lblStatus.Text = "[????]";
            lblType.Text = "[????]";
            lblFees.Text = "[????]";
            lblApplicant.Text = "[????]";
            lblDate.Text = "[????]";
            lblStatusDate.Text = "[????]";
            lblCreatedByUser.Text = "[????]";

        }

        //private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        //{
        //    frmShowPersonInfo frm = new frmShowPersonInfo(_Application.ApplicantPersonID);
        //    frm.ShowDialog();

        //    //Refresh
        //    LoadApplicationInfo(_ApplicationID);

        //}
    }
    }
