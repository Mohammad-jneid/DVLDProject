using DLVDProject.Tests;
using DVLD.Applications;
using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLVDProject
{
    public partial class frmLocalDrivingLesencesApp : Form
    {
        public frmLocalDrivingLesencesApp()
        {
            InitializeComponent();
        }
        private DataTable _dtAllLocalDrivingLicenseApplications;

        private void btnAddLocalDriving_Click(object sender, EventArgs e)
        {
            frmAdd_UpdateLocalDriving frmAdd_UpdateLocal = new frmAdd_UpdateLocalDriving();
            frmAdd_UpdateLocal.ShowDialog();
            Refresh();
            
        }
        void Refresh()
        {
                _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplications_View.GetData();
                 dgvLocalDrivingLicenseApplications.DataSource = _dtAllLocalDrivingLicenseApplications;
            if (dgvLocalDrivingLicenseApplications.Rows.Count > 0)
            {
                dgvLocalDrivingLicenseApplications.Width = 1400;

                dgvLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L.AppID";
                dgvLocalDrivingLicenseApplications.Columns[0].Width = 120;

                dgvLocalDrivingLicenseApplications.Columns[1].HeaderText = "Driving Class";
                dgvLocalDrivingLicenseApplications.Columns[1].Width = 300;

                dgvLocalDrivingLicenseApplications.Columns[2].HeaderText = "National No.";
                dgvLocalDrivingLicenseApplications.Columns[2].Width = 150;

                dgvLocalDrivingLicenseApplications.Columns[3].HeaderText = "Full Name";
                dgvLocalDrivingLicenseApplications.Columns[3].Width = 350;

                dgvLocalDrivingLicenseApplications.Columns[4].HeaderText = "Application Date";
                dgvLocalDrivingLicenseApplications.Columns[4].Width = 170;

                dgvLocalDrivingLicenseApplications.Columns[5].HeaderText = "Passed Tests";
                dgvLocalDrivingLicenseApplications.Columns[5].Width = 150;
            }
        }
        private void frmLocalDrivingLesencesApp_Load(object sender, EventArgs e)
        {
            Refresh();
        }
        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationInfo frmlocal = new frmLocalDrivingLicenseApplicationInfo((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frmlocal.ShowDialog();
            Refresh();
        }
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.Text != "")
                mtbSearch.Visible = true;
            else if(cbFilter.Text == "None")
                mtbSearch.Visible = false;
        }
        private void mtbSearch_TextChanged(object sender, EventArgs e)
        {
                string searchText = mtbSearch.Text.Replace("'", "''"); // Escape single quotes
                string columnName = cbFilter.Text;
            
            switch (cbFilter.Text)
            {

                case "L.D.L.AppID":
                    columnName = "LocalDrivingLicenseApplicationID";
                    break;

                case "National No.":
                    columnName = "NationalNo";
                    break;


                case "Full Name":
                    columnName = "FullName";
                    break;

                case "Status":
                    columnName = "Status";
                    break;


                default:
                    columnName = "None";
                    break;

            }


                // Check if the selected column exists in the DataTable

            if (dgvLocalDrivingLicenseApplications?.DataSource is DataTable dt && !string.IsNullOrWhiteSpace(cbFilter?.Text))
            {


                if (!dt.Columns.Contains(columnName))
                {
                    return; // Don't filter if the column doesn't exist in the DataTable
                }

                Type columnType = dt.Columns[columnName].DataType;

                // Clear filter if search text is empty
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    dt.DefaultView.RowFilter = ""; // Clear any existing filter
                    return;
                }

                // Apply filter based on column type
                if (columnType == typeof(string))
                {
                    // For string columns, we perform a LIKE operation
                    dt.DefaultView.RowFilter = $"{columnName} LIKE '%{searchText}%'";
                }
                else
                {
                    // For non-string columns, we convert to string and apply LIKE operation
                    dt.DefaultView.RowFilter = $"Convert([{columnName}], 'System.String') LIKE '%{searchText}%'";
                }
            }

        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdd_UpdateLocalDriving frmaddupdatelocal = new frmAdd_UpdateLocalDriving((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frmaddupdatelocal.ShowDialog();
            Refresh();
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to delete this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            LocalDrivingLicenseApplications LocalDrivingLicenseApplication =
                LocalDrivingLicenseApplications.Find(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.Delete())
                {
                    MessageBox.Show("Application Deleted Successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //refresh the form again.
                    Refresh();
                }
                else
                {
                    MessageBox.Show("Could not delete applicatoin, other data depends on it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            LocalDrivingLicenseApplications application = LocalDrivingLicenseApplications.Find((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            application.ApplicationStatus = LocalDrivingLicenseApplications.enApplicationStatus.Cancelled;
            application.LastStatusDate = DateTime.Now;
            if (application.Save())
            {
                MessageBox.Show("Application Canceled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Refresh();
            }
            else
            {
                MessageBox.Show("Failed to Cancel Type. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }

        private void sechduleVisualTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVisionTestApp frmVisionTestApp = new frmVisionTestApp((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value,clsTestTypes.enTestType.VisionTest);
            frmVisionTestApp.ShowDialog();
            Refresh();
        }

        private void secduToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int passedTests = clsLocalDrivingLicenseApplications_View.Find((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value).PassedTestCount;
            {
                switch (passedTests)
                {
                    case 0:
                        {
                            sechduleVisualTestToolStripMenuItem.Enabled = true;
                            seWritingStripMenuItem.Enabled = false;
                            sechduleStreetTestToolStripMenuItem.Enabled = false;
                            break;
                        }

                    case 1:
                        {
                            sechduleVisualTestToolStripMenuItem.Enabled = false;
                            seWritingStripMenuItem.Enabled = true;
                            sechduleStreetTestToolStripMenuItem.Enabled = false;
                            break;
                        }

                    case 2:
                        {
                            sechduleVisualTestToolStripMenuItem.Enabled = false;
                            seWritingStripMenuItem.Enabled = false;
                            sechduleStreetTestToolStripMenuItem.Enabled = true;
                            break;
                        }

                    default:
                        {
                            // في حال كانت القيمة خارج 0-2
                            sechduleVisualTestToolStripMenuItem.Enabled = false;
                            seWritingStripMenuItem.Enabled = false;
                            sechduleStreetTestToolStripMenuItem.Enabled = false;
                            break;
                        }
                }

                //// sechduleVisualTestToolStripMenuItem.Enabled = (passedTests>=1);
                //seWritingStripMenuItem.Enabled = (passedTests >= 1);
                //sechduleStreetTestToolStripMenuItem.Enabled = (passedTests >= 2);
            }
        }

        private void seToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVisionTestApp frmWritingTestApp = new frmVisionTestApp((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value, clsTestTypes.enTestType.WrittenTest);
            frmWritingTestApp.ShowDialog();
            Refresh();
        }

        private void sechduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVisionTestApp frmStreetTestApp = new frmVisionTestApp((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value,clsTestTypes.enTestType.StreetTest);
            frmStreetTestApp.ShowDialog();
            Refresh();
        }

        private void issueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            int LicenseID = LocalDrivingLicenseApplications.Find(
               LocalDrivingLicenseApplicationID).GetActiveLicenseID();

            if (LicenseID != -1)
            {
                frmShowLicense frmIssue = new frmShowLicense(LicenseID);
                frmIssue.ShowDialog();
                Refresh();
            }
            else
            {
                MessageBox.Show("No License Found!", "No License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }

        private void IssudToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LocalDrivingLicenseApplications _loc = LocalDrivingLicenseApplications.Find((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);

            int LicenseID = _loc.IssueLicenseForTheFirtTime("",clsGlobalClass.users.UserID);

            if (LicenseID != -1)
            {
                MessageBox.Show("License Issued Successfully with License ID = " + LicenseID.ToString(),
                    "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("License Was not Issued ! ",
                 "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdd_UpdatePerson frmadd = new frmAdd_UpdatePerson(-1);
            frmadd.ShowDialog();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

    }
}
