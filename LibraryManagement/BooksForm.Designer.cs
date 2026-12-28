namespace LibraryManagement
{
    partial class BooksForm
    {
        private void InitializeComponent()
        {
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();

            this.txtSearch.SetBounds(20, 22, 300, 23);
            this.btnSearch.Text = "Search Book"; this.btnSearch.SetBounds(330, 15, 120, 35);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.btnView.Text = "Available Books"; this.btnView.SetBounds(460, 15, 140, 35);
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            this.btnBorrow.Text = "Borrow Book"; this.btnBorrow.SetBounds(610, 15, 120, 35);
            this.btnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);
            this.grid.SetBounds(20, 65, 760, 340);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.MultiSelect = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 425);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Books";
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.txtSearch, this.btnSearch,
                this.btnView, this.btnBorrow, this.grid });
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch, btnView, btnBorrow;
        private System.Windows.Forms.DataGridView grid;
    }
}