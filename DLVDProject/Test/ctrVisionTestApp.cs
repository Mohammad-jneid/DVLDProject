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
    public partial class ctrVisionTestApp : UserControl
    {
        clsApplications _Application; 
        clsPerson _Person;

        public ctrVisionTestApp()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void ctrShowDetails_Load(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {

        }

        private void ctrVisionTestApp_Load(object sender, EventArgs e)
        {

        }

        private void lbPersonID_Click(object sender, EventArgs e)
        {

        }
        private void LlbViewPersonDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _Application = clsApplications.Find(Convert.ToInt32(lbApplicationID.Text));
            frmShowPersonDetails frmShowPersonDetails = new frmShowPersonDetails(_Application.ApplicantPersonID);
            frmShowPersonDetails.ShowDialog();

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void lbApplicationID_Click(object sender, EventArgs e)
        {
            
        }
    }
}
