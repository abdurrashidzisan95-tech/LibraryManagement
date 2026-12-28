namespace LibraryManagement
{
    partial class ManageMemberForm
    {
        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.btnView = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.grid.SetBounds(20, 20, 860, 360);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.MultiSelect = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.btnView.Text = "View"; this.btnView.SetBounds(20, 395, 120, 40);
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            this.btnDelete.Text = "Delete"; this.btnDelete.SetBounds(150, 395, 120, 40);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 450);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Member";
            this.Load += new System.EventHandler(this.Form_Load);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.grid, this.btnView, this.btnDelete });
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Button btnView, btnDelete;
    }
}