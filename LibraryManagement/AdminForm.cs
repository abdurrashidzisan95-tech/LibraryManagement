using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class AdminForm : Form
    {
        readonly int adminId;

        public AdminForm(int id)
        {
            InitializeComponent();
            adminId = id;
        }

        private void btnLibrarian_Click(object sender, EventArgs e) { new ManageLibrarianForm().ShowDialog(); }
        private void btnAccountant_Click(object sender, EventArgs e) { new ManageAccountantForm().ShowDialog(); }
        private void btnMember_Click(object sender, EventArgs e) { new ManageMemberForm().ShowDialog(); }
        private void btnNotice_Click(object sender, EventArgs e) { new ManageNoticeForm().ShowDialog(); }
        private void btnLogout_Click(object sender, EventArgs e) { Close(); }

        private void btnPassword_Click(object sender, EventArgs e)
        {
            var v = Ui.Input("Change Password", "Old Password*", "New Password*");
            if (v == null) return;
            try
            {
                int n = Db.Exec("UPDATE Users SET Password=@0 WHERE UserId=@1 AND Password=@2", v[1], adminId, v[0]);
                MessageBox.Show(n > 0 ? "Password changed successfully." : "Old password is incorrect.");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}