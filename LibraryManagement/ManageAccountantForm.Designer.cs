namespace LibraryManagement
{
    partial class ManageAccountantForm
    {
        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();

            this.lblName.Text = "Name"; this.lblName.SetBounds(20, 20, 200, 23);
            this.txtName.SetBounds(20, 45, 250, 23);
            this.lblEmail.Text = "Email"; this.lblEmail.SetBounds(20, 80, 200, 23);
            this.txtEmail.SetBounds(20, 105, 250, 23);
            this.lblPassword.Text = "Password"; this.lblPassword.SetBounds(20, 140, 200, 23);
            this.txtPassword.SetBounds(20, 165, 250, 23);
            this.txtPassword.UseSystemPasswordChar = true;

            this.btnAdd.Text = "Add"; this.btnAdd.SetBounds(20, 230, 120, 40);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnUpdate.Text = "Update"; this.btnUpdate.SetBounds(150, 230, 120, 40);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Text = "Delete"; this.btnDelete.SetBounds(20, 280, 120, 40);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnView.Text = "View"; this.btnView.SetBounds(150, 280, 120, 40);
            this.btnView.Click += new System.EventHandler(this.btnView_Click);

            this.grid.SetBounds(300, 20, 600, 400);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.MultiSelect = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellClick);

            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(920, 440);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Accountant";
            this.Load += new System.EventHandler(this.Form_Load);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblName, this.txtName, this.lblEmail,
                this.txtEmail, this.lblPassword, this.txtPassword, this.btnAdd, this.btnUpdate, this.btnDelete,
                this.btnView, this.grid });
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblName, lblEmail, lblPassword;
        private System.Windows.Forms.TextBox txtName, txtEmail, txtPassword;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete, btnView;
        private System.Windows.Forms.DataGridView grid;
    }
}