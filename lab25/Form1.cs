using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace lab25
{
    public partial class Form1 : Form
    {
        string connectionString =
        @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\Literature.mdb";

        public Form1()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Works";

                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Works (Title, AuthorID, GenreID) VALUES (?, ?, ?)";

                OleDbCommand cmd = new OleDbCommand(query, conn);

                cmd.Parameters.AddWithValue("@Title", textBoxTitle.Text);
                cmd.Parameters.AddWithValue("@AuthorID", Convert.ToInt32(textBoxAuthorID.Text));
                cmd.Parameters.AddWithValue("@GenreID", Convert.ToInt32(textBoxGenreID.Text));

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Додано!");
            LoadData();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Works WHERE Title LIKE ?";

                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@Title", "%" + textBoxTitle.Text + "%");

                DataTable table = new DataTable();
                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }
    }
}