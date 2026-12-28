using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    static class Db
    {
        const string Cs = @"Data Source=.\SQLEXPRESS;Initial Catalog=LibrarySystem;Integrated Security=True";

        static SqlCommand Cmd(SqlConnection c, string sql, object[] p)
        {
            var cmd = new SqlCommand(sql, c);
            for (int i = 0; i < p.Length; i++) cmd.Parameters.AddWithValue("@" + i, p[i]);
            return cmd;
        }

        public static DataTable Query(string sql, params object[] p)
        {
            using (var c = new SqlConnection(Cs))
            {
                var t = new DataTable();
                new SqlDataAdapter(Cmd(c, sql, p)).Fill(t);
                return t;
            }
        }

        public static int Exec(string sql, params object[] p)
        {
            using (var c = new SqlConnection(Cs))
            {
                c.Open();
                return Cmd(c, sql, p).ExecuteNonQuery();
            }
        }
    }

    static class Ui
    {
    
        public static string[] Input(string title, params string[] labels)
        {
            var f = new Form
            {
                Text = title,
                ClientSize = new Size(380, labels.Length * 40 + 80),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(216, 229, 242)
            };
            var boxes = new TextBox[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                boxes[i] = new TextBox
                {
                    Left = 140,
                    Top = 20 + i * 40,
                    Width = 210,
                    UseSystemPasswordChar = labels[i].EndsWith("*")
                };
                f.Controls.Add(new Label { Text = labels[i].TrimEnd('*'), Left = 20, Top = 23 + i * 40, Width = 115 });
                f.Controls.Add(boxes[i]);
            }
            var ok = new Button { Text = "OK", Left = 140, Top = labels.Length * 40 + 30, DialogResult = DialogResult.OK };
            f.Controls.Add(ok);
            f.AcceptButton = ok;
            if (f.ShowDialog() != DialogResult.OK) return null;

            var result = new string[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                result[i] = boxes[i].Text.Trim();
                if (result[i] == "") { MessageBox.Show("Sob field puron korun"); return null; }
            }
            return result;
        }
    }
}