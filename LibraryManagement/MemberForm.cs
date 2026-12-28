using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class MemberForm : Form
    {
        readonly int memberId;

        public MemberForm(int id)
        {
            InitializeComponent();
            memberId = id;
        }

        private void btnProfile_Click(object sender, EventArgs e) { new MyProfileForm(memberId).ShowDialog(); }
        private void btnBooks_Click(object sender, EventArgs e) { new BooksForm(memberId).ShowDialog(); }
        private void btnMyBooks_Click(object sender, EventArgs e) { new MyBooksForm(memberId).ShowDialog(); }
        private void btnFine_Click(object sender, EventArgs e) { new MyFineForm(memberId).ShowDialog(); }
        private void btnNotice_Click(object sender, EventArgs e) { new ViewNoticeForm().ShowDialog(); }
        private void btnLogout_Click(object sender, EventArgs e) { Close(); }

        private void btnPassword_Click(object sender, EventArgs e)
        {
            var v = Ui.Input("Change Password", "Old Password*", "New Password*");
            if (v == null) return;
            try
            {
                int n = Db.Exec("UPDATE Users SET Password=@0 WHERE UserId=@1 AND Password=@2", v[1], memberId, v[0]);
                MessageBox.Show(n > 0 ? "Password changed successfully." : "Old password is incorrect.");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}