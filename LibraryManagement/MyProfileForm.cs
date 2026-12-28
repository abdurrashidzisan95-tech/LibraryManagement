using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class MyProfileForm : Form
    {
        readonly int memberId;

        public MyProfileForm(int id)
        {
            InitializeComponent();
            memberId = id;
            Load += (s, e) => LoadData();
        }

        void LoadData()
        {
            try
            {
                var r = Db.Query("SELECT Name, Email, Phone FROM Users WHERE UserId=@0", memberId).Rows[0];
                txtName.Text = r["Name"].ToString();
                txtEmail.Text = r["Email"].ToString();
                txtPhone.Text = r["Phone"].ToString();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtPhone.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your name and phone.");
                return;
            }
            try
            {
                Db.Exec("UPDATE Users SET Name=@0, Phone=@1 WHERE UserId=@2",
                    txtName.Text.Trim(), txtPhone.Text.Trim(), memberId);
                MessageBox.Show("Profile updated successfully.");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}