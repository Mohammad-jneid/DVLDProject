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
    public partial class frmUpdateTestTypes : Form
    {
        clsTestTypes _TestTypes;
        int _TestTypesID;
        public frmUpdateTestTypes(int id)
        {
            _TestTypesID = id;
            InitializeComponent();
        }

        private void frmUpdateTestTypes_Load(object sender, EventArgs e)
        {
            _TestTypes = clsTestTypes.Find(_TestTypesID);
            mtbFees.Text = _TestTypes.TestTypeFees.ToString();
            mtbTitle.Text = _TestTypes.TestTypeTitle.ToString();
            lbID.Text = _TestTypes.TestTypeID.ToString();
            tbDescription.Text = _TestTypes.TestTypeDescription.ToString();


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbSave_Click(object sender, EventArgs e)
        {
            _TestTypes.TestTypeFees = Convert.ToInt32(mtbFees.Text);
            _TestTypes.TestTypeID = Convert.ToInt32(lbID.Text);
            _TestTypes.TestTypeTitle = mtbTitle.Text;
            _TestTypes.TestTypeDescription = tbDescription.Text.ToString();

            if (_TestTypes.Save())
            {
                MessageBox.Show("Application Type saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to save the Application Type. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
    }
}
