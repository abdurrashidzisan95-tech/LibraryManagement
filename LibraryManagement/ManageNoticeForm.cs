using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class ManageNoticeForm : Form
    {
        object selectedId;

        public ManageNoticeForm() { InitializeComponent(); }

        private void Form_Load(object sender, EventArgs e) { LoadData(); }
        private void btnView_Click(object sender, EventArgs e) { LoadData(); }

        void LoadData()
        {
            try
            {
                grid.DataSource = Db.Query("SELECT NoticeId, Title, Details, NoticeDate FROM Notices ORDER BY NoticeId DESC");
                grid.ClearSelection();
                selectedId = null;
                txtTitle.Clear(); txtDetails.Clear();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = grid.Rows[e.RowIndex];
            selectedId = row.Cells["NoticeId"].Value;
            txtTitle.Text = row.Cells["Title"].Value.ToString();
            txtDetails.Text = row.Cells["Details"].Value.ToString();
        }

        void Run(string message, string sql, params object[] p)
        {
            try
            {
                Db.Exec(sql, p);
                MessageBox.Show(message);
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        bool ValidInput()
        {
            if (txtTitle.Text.Trim() != "" && txtDetails.Text.Trim() != "") return true;
            MessageBox.Show("Please enter the title and details.");
            return false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidInput())
                Run("Notice added successfully.", "INSERT INTO Notices(Title,Details) VALUES(@0,@1)",
                    txtTitle.Text.Trim(), txtDetails.Text.Trim());
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == null) { MessageBox.Show("Please select a notice."); return; }
            if (ValidInput())
                Run("Notice updated successfully.", "UPDATE Notices SET Title=@0, Details=@1 WHERE NoticeId=@2",
                    txtTitle.Text.Trim(), txtDetails.Text.Trim(), selectedId);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == null) { MessageBox.Show("Please select a notice."); return; }
            if (MessageBox.Show("Delete this notice?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Run("Notice deleted successfully.", "DELETE FROM Notices WHERE NoticeId=@0", selectedId);
        }
    }
}