using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class MyFineForm : Form
    {
        readonly int memberId;
        const string Paid = "ISNULL((SELECT SUM(Amount) FROM Payments p WHERE p.IssueId=i.IssueId),0)";

        public MyFineForm(int id)
        {
            InitializeComponent();
            memberId = id;
            Load += btnFine_Click;
        }

        void Show(string sql)
        {
            try { grid.DataSource = Db.Query(sql, memberId); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnFine_Click(object sender, EventArgs e)
        {
            Show("SELECT b.Title, i.Fine, i.Fine - " + Paid + " AS Due FROM Issues i " +
                "JOIN Books b ON b.BookId=i.BookId WHERE i.MemberId=@0 AND i.Fine > " + Paid);
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            Show("SELECT p.PaymentId, b.Title, p.Amount, p.PaymentDate FROM Payments p " +
                "JOIN Issues i ON i.IssueId=p.IssueId JOIN Books b ON b.BookId=i.BookId WHERE i.MemberId=@0");
        }
    }
}