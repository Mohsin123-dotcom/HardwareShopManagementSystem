using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace HardwareShopManagementSystem
{
    public partial class Catgories : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        int selectedId = -1;

        public Catgories()
        {
            InitializeComponent();
        }

        private void Catgories_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            var conn = db.GetConnection();
            conn.Open();
            string query = "SELECT * FROM Categories";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            SqliteDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            conn.Close();
            dataGridView1.DataSource = dt;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (maskedTextBox1.Text.Trim() == "")
            {
                MessageBox.Show("Category Name bharo!");
                return;
            }

            var conn = db.GetConnection();
            conn.Open();
            string query = "INSERT INTO Categories (CategoryName) VALUES (@name)";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", maskedTextBox1.Text.Trim());
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Category Add Ho Gayi!");
            maskedTextBox1.Text = "";
            LoadCategories();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pehle koi category select karo!");
                return;
            }

            var conn = db.GetConnection();
            conn.Open();
            string query = "UPDATE Categories SET CategoryName=@name WHERE Id=@id";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", maskedTextBox1.Text.Trim());
            cmd.Parameters.AddWithValue("@id", selectedId);
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Category Update Ho Gayi!");
            maskedTextBox1.Text = "";
            LoadCategories();
            selectedId = -1;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pehle koi category select karo!");
                return;
            }

            DialogResult result = MessageBox.Show("Delete karna chahte hain?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                var conn = db.GetConnection();
                conn.Open();
                string query = "DELETE FROM Categories WHERE Id=@id";
                SqliteCommand cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Category Delete Ho Gayi!");
                maskedTextBox1.Text = "";
                LoadCategories();
                selectedId = -1;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                maskedTextBox1.Text = row.Cells["CategoryName"].Value.ToString();
            }
        }
        private void label7_Click(object sender, EventArgs e)
        {
            items itemForm = new items();
            itemForm.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            // Already Categories form hai
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Customer customerForm = new Customer();
            customerForm.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Billing billingForm = new Billing();
            billingForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void label15_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}