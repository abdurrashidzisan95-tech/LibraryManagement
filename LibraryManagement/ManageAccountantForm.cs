using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class ManageAccountantForm : Form
    {
        object selectedId;

        public ManageAccountantForm() { InitializeComponent(); }

        private void Form_Load(object sender, EventArgs e) { LoadData(); }
        private void btnView_Click(object sender, EventArgs e) { LoadData(); }

        void LoadData()
        {
            try
            {
                grid.DataSource = Db.Query("SELECT UserId, Name, Email FROM Users WHERE Role='Accountant' AND IsActive=1");
                grid.ClearSelection();
                selectedId = null;
                txtName.Clear(); txtEmail.Clear(); txtPassword.Clear();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = grid.Rows[e.RowIndex];
            selectedId = row.Cells["UserId"].Value;
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || !txtEmail.Text.Contains("@") || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter a valid name, email and password.");
                return;
            }
            Run("Accountant added successfully.",
                "INSERT INTO Users(Name,Email,Password,Role) VALUES(@0,@1,@2,'Accountant')",
                txtName.Text.Trim(), txtEmail.Text.Trim(), txtPassword.Text);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == null || txtName.Text.Trim() == "" || !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Please select a row and enter a valid name and email.");
                return;
            }
            Run("Accountant updated successfully.", "UPDATE Users SET Name=@0, Email=@1, " +
                "Password=CASE WHEN @2='' THEN Password ELSE @2 END WHERE UserId=@3",
                txtName.Text.Trim(), txtEmail.Text.Trim(), txtPassword.Text, selectedId);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == null) { MessageBox.Show("Please select an accountant."); return; }
            if (MessageBox.Show("Delete this accountant?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Run("Accountant deleted successfully.", "UPDATE Users SET IsActive=0 WHERE UserId=@0", selectedId);
        }
    }
}