namespace DLVDProject
{
    partial class frmLocalDrivingLesencesApp
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLocalDrivingLesencesApp));
            this.cbFilter = new System.Windows.Forms.ComboBox();
            this.mtbSearch = new System.Windows.Forms.MaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvLocalDrivingLicenseApplications = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewPersonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.secduToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sechduleVisualTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.seWritingStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sechduleStreetTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.IssudToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showlicenseStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnLocalDriving = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicenseApplications)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // cbFilter
            // 
            this.cbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilter.Font = new System.Drawing.Font("PMingLiU-ExtB", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilter.FormattingEnabled = true;
            this.cbFilter.Items.AddRange(new object[] {
            "LocalDrivingLicenseApplicationID",
            "NationalNo"});
            this.cbFilter.Location = new System.Drawing.Point(12, 172);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(166, 28);
            this.cbFilter.TabIndex = 15;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // mtbSearch
            // 
            this.mtbSearch.Font = new System.Drawing.Font("PMingLiU-ExtB", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mtbSearch.Location = new System.Drawing.Point(202, 169);
            this.mtbSearch.Name = "mtbSearch";
            this.mtbSearch.Size = new System.Drawing.Size(185, 31);
            this.mtbSearch.TabIndex = 14;
            this.mtbSearch.Visible = false;
            this.mtbSearch.TextChanged += new System.EventHandler(this.mtbSearch_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(431, 140);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(576, 38);
            this.label1.TabIndex = 13;
            this.label1.Text = "Local Driving Lesences Applications";
            // 
            // dgvLocalDrivingLicenseApplications
            // 
            dataGridViewCellStyle1.Font = new System.Drawing.Font("PMingLiU-ExtB", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvLocalDrivingLicenseApplications.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLocalDrivingLicenseApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLocalDrivingLicenseApplications.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvLocalDrivingLicenseApplications.ColumnHeadersHeight = 29;
            this.dgvLocalDrivingLicenseApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLocalDrivingLicenseApplications.ContextMenuStrip = this.contextMenuStrip1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("PMingLiU-ExtB", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.MenuHighlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLocalDrivingLicenseApplications.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLocalDrivingLicenseApplications.Location = new System.Drawing.Point(12, 242);
            this.dgvLocalDrivingLicenseApplications.Name = "dgvLocalDrivingLicenseApplications";
            this.dgvLocalDrivingLicenseApplications.ReadOnly = true;
            this.dgvLocalDrivingLicenseApplications.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("PMingLiU-ExtB", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvLocalDrivingLicenseApplications.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvLocalDrivingLicenseApplications.RowTemplate.Height = 24;
            this.dgvLocalDrivingLicenseApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLocalDrivingLicenseApplications.Size = new System.Drawing.Size(1614, 375);
            this.dgvLocalDrivingLicenseApplications.TabIndex = 18;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.showDetailsToolStripMenuItem,
            this.addNewPersonToolStripMenuItem,
            this.cancelToolStripMenuItem,
            this.secduToolStripMenuItem,
            this.IssudToolStripMenuItem,
            this.showlicenseStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(219, 240);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = global::DLVDProject.Properties.Resources.edit_32;
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Image = global::DLVDProject.Properties.Resources.Delete_32;
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // showDetailsToolStripMenuItem
            // 
            this.showDetailsToolStripMenuItem.Image = global::DLVDProject.Properties.Resources.view_detail_big;
            this.showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
            this.showDetailsToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.showDetailsToolStripMenuItem.Text = "Show Details";
            this.showDetailsToolStripMenuItem.Click += new System.EventHandler(this.showDetailsToolStripMenuItem_Click);
            // 
            // addNewPersonToolStripMenuItem
            // 
            this.addNewPersonToolStripMenuItem.Image = global::DLVDProject.Properties.Resources.Add_Person_40;
            this.addNewPersonToolStripMenuItem.Name = "addNewPersonToolStripMenuItem";
            this.addNewPersonToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.addNewPersonToolStripMenuItem.Text = "Add New Person";
            this.addNewPersonToolStripMenuItem.Click += new System.EventHandler(this.addNewPersonToolStripMenuItem_Click);
            // 
            // cancelToolStripMenuItem
            // 
            this.cancelToolStripMenuItem.Name = "cancelToolStripMenuItem";
            this.cancelToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.cancelToolStripMenuItem.Text = "Cancel";
            this.cancelToolStripMenuItem.Click += new System.EventHandler(this.cancelToolStripMenuItem_Click);
            // 
            // secduToolStripMenuItem
            // 
            this.secduToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sechduleVisualTestToolStripMenuItem,
            this.seWritingStripMenuItem,
            this.sechduleStreetTestToolStripMenuItem});
            this.secduToolStripMenuItem.Name = "secduToolStripMenuItem";
            this.secduToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.secduToolStripMenuItem.Text = "Secdule Tests";
            this.secduToolStripMenuItem.Click += new System.EventHandler(this.secduToolStripMenuItem_Click);
            // 
            // sechduleVisualTestToolStripMenuItem
            // 
            this.sechduleVisualTestToolStripMenuItem.Name = "sechduleVisualTestToolStripMenuItem";
            this.sechduleVisualTestToolStripMenuItem.Size = new System.Drawing.Size(230, 26);
            this.sechduleVisualTestToolStripMenuItem.Text = "Sechdule visual test";
            this.sechduleVisualTestToolStripMenuItem.Click += new System.EventHandler(this.sechduleVisualTestToolStripMenuItem_Click);
            // 
            // seWritingStripMenuItem
            // 
            this.seWritingStripMenuItem.Name = "seWritingStripMenuItem";
            this.seWritingStripMenuItem.Size = new System.Drawing.Size(230, 26);
            this.seWritingStripMenuItem.Text = "Sechdule writing test";
            this.seWritingStripMenuItem.Click += new System.EventHandler(this.seToolStripMenuItem_Click);
            // 
            // sechduleStreetTestToolStripMenuItem
            // 
            this.sechduleStreetTestToolStripMenuItem.Name = "sechduleStreetTestToolStripMenuItem";
            this.sechduleStreetTestToolStripMenuItem.Size = new System.Drawing.Size(230, 26);
            this.sechduleStreetTestToolStripMenuItem.Text = "Sechdule street test";
            this.sechduleStreetTestToolStripMenuItem.Click += new System.EventHandler(this.sechduleStreetTestToolStripMenuItem_Click);
            // 
            // IssudToolStripMenuItem
            // 
            this.IssudToolStripMenuItem.Name = "IssudToolStripMenuItem";
            this.IssudToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.IssudToolStripMenuItem.Text = "Issue Driving License";
            this.IssudToolStripMenuItem.Click += new System.EventHandler(this.IssudToolStripMenuItem_Click);
            // 
            // showlicenseStripMenuItem
            // 
            this.showlicenseStripMenuItem.Name = "showlicenseStripMenuItem";
            this.showlicenseStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.showlicenseStripMenuItem.Text = "Show License";
            this.showlicenseStripMenuItem.Click += new System.EventHandler(this.issueToolStripMenuItem_Click);
            // 
            // btnLocalDriving
            // 
            this.btnLocalDriving.BackColor = System.Drawing.Color.Gainsboro;
            this.btnLocalDriving.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLocalDriving.Image = ((System.Drawing.Image)(resources.GetObject("btnLocalDriving.Image")));
            this.btnLocalDriving.Location = new System.Drawing.Point(1576, 172);
            this.btnLocalDriving.Name = "btnLocalDriving";
            this.btnLocalDriving.Size = new System.Drawing.Size(73, 63);
            this.btnLocalDriving.TabIndex = 17;
            this.btnLocalDriving.UseVisualStyleBackColor = false;
            this.btnLocalDriving.Click += new System.EventHandler(this.btnAddLocalDriving_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DLVDProject.Properties.Resources.Add_New_User_72;
            this.pictureBox1.Location = new System.Drawing.Point(646, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(128, 113);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // frmLocalDrivingLesencesApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1713, 643);
            this.Controls.Add(this.dgvLocalDrivingLicenseApplications);
            this.Controls.Add(this.btnLocalDriving);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.mtbSearch);
            this.Controls.Add(this.cbFilter);
            this.Name = "frmLocalDrivingLesencesApp";
            this.Text = "frmLocalDrivingLesencesApp";
            this.Load += new System.EventHandler(this.frmLocalDrivingLesencesApp_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicenseApplications)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView DGVLocalDrivingLecencesAppDGVLocalDrivingLecencesApp;
        private System.Windows.Forms.ComboBox cbFilter;
        private System.Windows.Forms.MaskedTextBox mtbSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnLocalDriving;
        private System.Windows.Forms.DataGridView dgvLocalDrivingLicenseApplications;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewPersonToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cancelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem secduToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sechduleVisualTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem seWritingStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sechduleStreetTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showlicenseStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem IssudToolStripMenuItem;
    }
}