namespace LibraryManagement
{
    partial class MyProfileForm
    {
        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblName.Text = "Name"; this.lblName.SetBounds(30, 33, 110, 23);
            this.txtName.SetBounds(150, 30, 230, 23);
            this.lblEmail.Text = "Email"; this.lblEmail.SetBounds(30, 73, 110, 23);
            this.txtEmail.SetBounds(150, 70, 230, 23);
            this.txtEmail.ReadOnly = true;
            this.lblPhone.Text = "Phone"; this.lblPhone.SetBounds(30, 113, 110, 23);
            this.txtPhone.SetBounds(150, 110, 230, 23);
            this.btnUpdate.Text = "Update Profile"; this.btnUpdate.SetBounds(150, 155, 150, 40);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(420, 220);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Profile";
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblName, this.txtName,
                this.lblEmail, this.txtEmail, this.lblPhone, this.txtPhone, this.btnUpdate });
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblName, lblEmail, lblPhone;
        private System.Windows.Forms.TextBox txtName, txtEmail, txtPhone;
        private System.Windows.Forms.Button btnUpdate;
    }
}