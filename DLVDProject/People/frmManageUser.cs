using System;
using System.Data;
using System.Windows.Forms;
namespace DLVDProject
{
    public partial class frmManageUser : Form
    {
        public frmManageUser()
        {
            InitializeComponent();
        }
        private void _RefreshContactsList()
        {
            DGVUserList.DataSource = clsUsers.GetData();
            LbRecord.Text = clsUsers.GetCount().ToString();
            //DGVUserList.DataSource = clsUsers.GetData();
            //LbRecord.Text = clsUsers.GetCount();
        }
        private void frmManageUser_Load(object sender, EventArgs e)
        {
            _RefreshContactsList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdd_UpdateUser frmAdd_UdateUser = new frmAdd_UpdateUser((int)DGVUserList.CurrentRow.Cells[0].Value);
            frmAdd_UdateUser.ShowDialog();
            _RefreshContactsList();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {

            frmAdd_UpdateUser frmAdd_UdateUser = new frmAdd_UpdateUser(-1);
            frmAdd_UdateUser.ShowDialog();
            _RefreshContactsList();
        }

        /*    private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
            {
                mtbSearch.ReadOnly = string.IsNullOrWhiteSpace(cbFilter.Text);
                mtbSearch.Clear(); // Clear previous search text

                if (cbFilter.Text == "IsActive")
                {
                    cbFilterIsActive.Visible = true;
                    mtbSearch.Visible = false;
                    _IsActriveMode = true;
                }
                else if (cbFilter.Text == "None")
                {
                    cbFilterIsActive.Visible = false;
                    mtbSearch.Visible = false;
                    cbFilterIsActive.Text = "No";
                }
                else
                {
                    cbFilterIsActive.Visible = false;
                    mtbSearch.Visible = true;
                    _IsActriveMode = false;
                }
            }*/

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            mtbSearch.ReadOnly = string.IsNullOrWhiteSpace(cbFilter.Text);
            mtbSearch.Clear(); // Clear previous search text

            if (cbFilter.Text == "IsActive")
            {
                cbFilterIsActive.Visible = true;
                mtbSearch.Visible = false;
                _IsActriveMode = true;
            }
            else if (cbFilter.Text == "None")
            {
                cbFilterIsActive.Visible = false;
                mtbSearch.Visible = false;
                cbFilterIsActive.Text = "No";

                // Clear the filter when 'None' is selected
                if (DGVUserList?.DataSource is DataTable dt)
                {
                    dt.DefaultView.RowFilter = "";
                }
            }
            else
            {
                cbFilterIsActive.Visible = false;
                mtbSearch.Visible = true;
                _IsActriveMode = false;
            }
        }

        bool _IsActriveMode = false;

        private void mtbSearch_TextChanged(object sender, EventArgs e)
        {
            if (cbFilter?.Text == "All")
            {
                if (DGVUserList?.DataSource is DataTable dtNone)
                {
                    dtNone.DefaultView.RowFilter = ""; // Clear any filters
                }
                return; // Skip filtering
            }

            if (DGVUserList?.DataSource is DataTable dt && !string.IsNullOrWhiteSpace(cbFilter?.Text))
            {
                string columnName = cbFilter.Text;
                string searchText = mtbSearch.Text.Replace("'", "''"); // Escape single quotes

                // Check if the selected column exists
                if (!dt.Columns.Contains(columnName))
                    return;

                Type columnType = dt.Columns[columnName].DataType;

                // Filtering for boolean column (IsActiveMode)
                if (_IsActriveMode)
                {
                    string filterValue = cbFilterIsActive.Text.Trim().ToLower();

                    if (filterValue == "yes")
                        dt.DefaultView.RowFilter = $"[{columnName}] = true";
                    else if (filterValue == "no")
                        dt.DefaultView.RowFilter = $"[{columnName}] = false";
                    else
                        dt.DefaultView.RowFilter = "";

                    return; // Done filtering in boolean mode
                }

                // If no search text, clear the filter
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    dt.DefaultView.RowFilter = "";
                    return;
                }

                // Filtering for other types
                if (columnType == typeof(string))
                {
                    dt.DefaultView.RowFilter = $"[{columnName}] LIKE '%{searchText}%'";
                }
                else
                {
                    dt.DefaultView.RowFilter = $"Convert([{columnName}], 'System.String') LIKE '%{searchText}%'";
                }
            }
        }


        private void mtbSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "PersonID")
            {
                // Allow control keys (like Backspace), and digits only
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true; // Block the key press
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete User [" + DGVUserList.CurrentRow.Cells[0].Value + "]",
       "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)

            {

                //Perform Delele and refresh
                if (clsUsers.DeletedUser((int)DGVUserList.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("User Deleted Successfully.");
                    _RefreshContactsList();
                }

                else
                    MessageBox.Show("User is not deleted.");

            }
            _RefreshContactsList();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserDetails frmShowUserDetails = new frmShowUserDetails((int)DGVUserList.CurrentRow.Cells[0].Value);
            frmShowUserDetails.ShowDialog();

            _RefreshContactsList();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
