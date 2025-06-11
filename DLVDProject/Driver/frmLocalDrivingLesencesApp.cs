using DLVDProject.Tests.Writing;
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
    public partial class frmLocalDrivingLesencesApp : Form
    {
        public frmLocalDrivingLesencesApp()
        {
            InitializeComponent();
        }

        private void btnLocalDriving_Click(object sender, EventArgs e)
        {
            frmAdd_UpdateLocalDriving frmAdd_UpdateLocal = new frmAdd_UpdateLocalDriving();
            frmAdd_UpdateLocal.ShowDialog();
        }

        private void DGVUserList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        void Refrech()
        {
            DataTable dt = clsApplications.GetAllApplications();
            dgvlocaldrivinglicenseapp.DataSource = dt;
           

        }
        private void frmLocalDrivingLesencesApp_Load(object sender, EventArgs e)
        {
            Refrech();
        }

        private void mtbSearch_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.Text != "")
                mtbSearch.Visible = true;
            else if(cbFilter.Text == "None")
                mtbSearch.Visible = false;
        }

        private void cbFilter_TextChanged(object sender, EventArgs e)
        {

        }

        private void DGVPeopleList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void mtbSearch_TextChanged(object sender, EventArgs e)
        {
            
            if (dgvlocaldrivinglicenseapp?.DataSource is DataTable dt && !string.IsNullOrWhiteSpace(cbFilter?.Text))
            {


                string columnName = cbFilter.Text;
                string searchText = mtbSearch.Text.Replace("'", "''"); // Escape single quotes

                // Check if the selected column exists in the DataTable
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

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int applicationid = LocalDrivingLicenseApplications.Find((int)dgvlocaldrivinglicenseapp.CurrentRow.Cells[0].Value).ApplicationID;

            clsApplications applications = clsApplications.Find(applicationid);
            applications.ApplicationStatus = 2;
            if (applications.Save())
            {
                MessageBox.Show("Application Canceled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to Cancel Type. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        
        }

        private void sechduleVisualTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVisionTestApp frmVisionTestApp = new frmVisionTestApp((int)dgvlocaldrivinglicenseapp.CurrentRow.Cells[0].Value);
            frmVisionTestApp.ShowDialog();
        }

        private void secduToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int passedTests = clsLocalDrivingLicenseApplications_View.Find((int)dgvlocaldrivinglicenseapp.CurrentRow.Cells[0].Value).PassedTestCount;
            {
                // sechduleVisualTestToolStripMenuItem.Enabled = (passedTests>=1);
                seToolStripMenuItem.Enabled = (passedTests >= 1);
                sechduleStreetTestToolStripMenuItem.Enabled = (passedTests >= 2);
            }
        }

        private void seToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmWritingTest frmWritingTestApp = new frmWritingTest((int)dgvlocaldrivinglicenseapp.CurrentRow.Cells[0].Value);
            frmWritingTest.ShowDialog();
        }
    }
}
