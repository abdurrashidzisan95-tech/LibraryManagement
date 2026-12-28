namespace LibraryManagement
{
    partial class MemberForm
    {
        private void InitializeComponent()
        {
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnBooks = new System.Windows.Forms.Button();
            this.btnMyBooks = new System.Windows.Forms.Button();
            this.btnFine = new System.Windows.Forms.Button();
            this.btnNotice = new System.Windows.Forms.Button();
            this.btnPassword = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnProfile
            // 
            this.btnProfile.Location = new System.Drawing.Point(68, 30);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(188, 45);
            this.btnProfile.TabIndex = 0;
            this.btnProfile.Text = "My Profile";
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // btnBooks
            // 
            this.btnBooks.Location = new System.Drawing.Point(437, 30);
            this.btnBooks.Name = "btnBooks";
            this.btnBooks.Size = new System.Drawing.Size(196, 45);
            this.btnBooks.TabIndex = 1;
            this.btnBooks.Text = "Books";
            this.btnBooks.Click += new System.EventHandler(this.btnBooks_Click);
            // 
            // btnMyBooks
            // 
            this.btnMyBooks.Location = new System.Drawing.Point(68, 141);
            this.btnMyBooks.Name = "btnMyBooks";
            this.btnMyBooks.Size = new System.Drawing.Size(192, 47);
            this.btnMyBooks.TabIndex = 2;
            this.btnMyBooks.Text = "My Books";
            this.btnMyBooks.Click += new System.EventHandler(this.btnMyBooks_Click);
            // 
            // btnFine
            // 
            this.btnFine.Location = new System.Drawing.Point(437, 141);
            this.btnFine.Name = "btnFine";
            this.btnFine.Size = new System.Drawing.Size(196, 38);
            this.btnFine.TabIndex = 3;
            this.btnFine.Text = "Fine && Payment";
            this.btnFine.Click += new System.EventHandler(this.btnFine_Click);
            // 
            // btnNotice
            // 
            this.btnNotice.Location = new System.Drawing.Point(68, 255);
            this.btnNotice.Name = "btnNotice";
            this.btnNotice.Size = new System.Drawing.Size(192, 47);
            this.btnNotice.TabIndex = 4;
            this.btnNotice.Text = "Notice";
            this.btnNotice.Click += new System.EventHandler(this.btnNotice_Click);
            // 
            // btnPassword
            // 
            this.btnPassword.Location = new System.Drawing.Point(437, 255);
            this.btnPassword.Name = "btnPassword";
            this.btnPassword.Size = new System.Drawing.Size(196, 47);
            this.btnPassword.TabIndex = 5;
            this.btnPassword.Text = "Change Password";
            this.btnPassword.Click += new System.EventHandler(this.btnPassword_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(233, 362);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(198, 35);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // MemberForm
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(720, 486);
            this.Controls.Add(this.btnProfile);
            this.Controls.Add(this.btnBooks);
            this.Controls.Add(this.btnMyBooks);
            this.Controls.Add(this.btnFine);
            this.Controls.Add(this.btnNotice);
            this.Controls.Add(this.btnPassword);
            this.Controls.Add(this.btnLogout);
            this.Name = "MemberForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Member Dashboard";
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button btnProfile, btnBooks, btnMyBooks, btnFine, btnNotice, btnPassword, btnLogout;
    }
}