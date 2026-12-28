using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class ManageMemberForm : Form
    {
        public ManageMemberForm() { InitializeComponent(); }

        private void Form_Load(object sender, EventArgs e) { LoadData(); }
        private void btnView_Click(object sender, EventArgs e) { LoadData(); }

        void LoadData()
        {
            try
            {
                grid.DataSource = Db.Query("SELECT UserId, Name, Email, Department, Gender, Address " +
                    "FROM Users WHERE Role='Member' AND IsActive=1");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Please select a member."); return; }
            if (MessageBox.Show("Delete this member?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                int n = Db.Exec("UPDATE Users SET IsActive=0 WHERE UserId=@0 AND NOT EXISTS" +
                    "(SELECT 1 FROM Issues WHERE MemberId=@0 AND ReturnDate IS NULL)",
                    grid.SelectedRows[0].Cells["UserId"].Value);
                MessageBox.Show(n > 0 ? "Member deleted successfully." : "This member has not returned all books.");
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}