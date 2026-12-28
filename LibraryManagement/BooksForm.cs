using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class BooksForm : Form
    {
        readonly int memberId;

        public BooksForm(int id)
        {
            InitializeComponent();
            memberId = id;
            Load += (s, e) => LoadData("");
        }

        void LoadData(string text)
        {
            try
            {
                grid.DataSource = Db.Query("SELECT BookId, Title, Author, Category, Quantity AS Available FROM Books " +
                    "WHERE IsActive=1 AND Quantity>0 AND (Title LIKE @0 OR Author LIKE @0 OR Category LIKE @0)",
                    "%" + text + "%");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnSearch_Click(object sender, EventArgs e) { LoadData(txtSearch.Text.Trim()); }
        private void btnView_Click(object sender, EventArgs e) { txtSearch.Clear(); LoadData(""); }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) { MessageBox.Show("Please select a book."); return; }
            try
            {
                int n = Db.Exec("SET XACT_ABORT ON; BEGIN TRAN; " +
                    "UPDATE Books SET Quantity=Quantity-1 WHERE BookId=@0 AND Quantity>0 AND IsActive=1 " +
                    "AND NOT EXISTS(SELECT 1 FROM Issues WHERE BookId=@0 AND MemberId=@1 AND ReturnDate IS NULL); " +
                    "IF @@ROWCOUNT=1 INSERT INTO Issues(BookId,MemberId,IssueDate,DueDate) " +
                    "VALUES(@0,@1,GETDATE(),DATEADD(day,14,GETDATE())); COMMIT",
                    grid.CurrentRow.Cells["BookId"].Value, memberId);
                MessageBox.Show(n > 0 ? "Book borrowed for 14 days." : "You already have this book or it is unavailable.");
                LoadData("");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}