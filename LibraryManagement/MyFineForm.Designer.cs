namespace LibraryManagement
{
    partial class MyFineForm
    {
        private void InitializeComponent()
        {
            this.btnFine = new System.Windows.Forms.Button();
            this.btnPayment = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();

            this.btnFine.Text = "View Fine"; this.btnFine.SetBounds(20, 15, 170, 35);
            this.btnFine.Click += new System.EventHandler(this.btnFine_Click);
            this.btnPayment.Text = "View Payment History"; this.btnPayment.SetBounds(200, 15, 170, 35);
            this.btnPayment.Click += new System.EventHandler(this.btnPayment_Click);
            this.grid.SetBounds(20, 65, 760, 340);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 425);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fine and Payment";
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnFine, this.btnPayment, this.grid });
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnFine, btnPayment;
        private System.Windows.Forms.DataGridView grid;
    }
}