namespace DLVDProject
{
    partial class frmAdd_UpdatePerson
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
        /// Required method for Designer support - do not modify frmAdd_UpdatePerson
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdd_UpdatePerson));
            this.lblTitle = new System.Windows.Forms.Label();
            this.lbSave = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.ctrAdd_UpdatePerson = new DLVDProject.ctrAdd_UpdatePerson();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Red;
            this.lblTitle.Location = new System.Drawing.Point(408, 23);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(277, 38);
            this.lblTitle.TabIndex = 52;
            this.lblTitle.Text = "Add New Person";
            // 
            // lbSave
            // 
            this.lbSave.BackColor = System.Drawing.Color.Transparent;
            this.lbSave.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSave.Image = global::DLVDProject.Properties.Resources.Save_321;
            this.lbSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbSave.Location = new System.Drawing.Point(814, 542);
            this.lbSave.Name = "lbSave";
            this.lbSave.Size = new System.Drawing.Size(100, 41);
            this.lbSave.TabIndex = 54;
            this.lbSave.Text = "Save";
            this.lbSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbSave.UseVisualStyleBackColor = false;
            this.lbSave.Click += new System.EventHandler(this.lbSave_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(695, 543);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 41);
            this.button2.TabIndex = 53;
            this.button2.Text = "Close";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ctrAdd_UpdatePerson
            // 
            this.ctrAdd_UpdatePerson.Location = new System.Drawing.Point(13, 87);
            this.ctrAdd_UpdatePerson.Margin = new System.Windows.Forms.Padding(4);
            this.ctrAdd_UpdatePerson.Name = "ctrAdd_UpdatePerson";
            this.ctrAdd_UpdatePerson.Size = new System.Drawing.Size(1050, 462);
            this.ctrAdd_UpdatePerson.TabIndex = 0;
            this.ctrAdd_UpdatePerson.Load += new System.EventHandler(this.ctrAdd_UpdatePerson_Load);
            // 
            // frmAdd_UpdatePerson
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1079, 608);
            this.Controls.Add(this.lbSave);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.ctrAdd_UpdatePerson);
            this.Name = "frmAdd_UpdatePerson";
            this.Text = "Add_UpdatePerson";
            this.Load += new System.EventHandler(this.Add_UpdatePerson_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrAdd_UpdatePerson ctrAdd_UpdatePerson;
        public System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button lbSave;
        private System.Windows.Forms.Button button2;
    }
}
