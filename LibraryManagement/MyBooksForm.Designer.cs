namespace LibraryManagement
{
    partial class MyBooksForm
    {
        private void InitializeComponent()
        {
            this.btnIssued = new System.Windows.Forms.Button();
            this.btnRenew = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();

            this.btnIssued.Text = "My Borrowed Books"; this.btnIssued.SetBounds(20, 15, 170, 35);
            this.btnIssued.Click += new System.EventHandler(this.btnIssued_Click);
            this.btnRenew.Text = "Renew Book"; this.btnRenew.SetBounds(200, 15, 170, 35);
            this.btnRenew.Click += new System.EventHandler(this.btnRenew_Click);
            this.btnHistory.Text = "Borrow History"; this.btnHistory.SetBounds(380, 15, 170, 35);
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            this.grid.SetBounds(20, 65, 760, 340);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.MultiSelect = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 425);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Books";
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnIssued, this.btnRenew,
                this.btnHistory, this.grid });
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnIssued, btnRenew, btnHistory;
        private System.Windows.Forms.DataGridView grid;
    }
}