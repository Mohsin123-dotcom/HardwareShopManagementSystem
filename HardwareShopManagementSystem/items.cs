using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace HardwareShopManagementSystem
{
    public partial class items : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        int selectedId = -1;

        public items()
        {
            InitializeComponent();
        }

        private void items_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadItems();
        }

        private void LoadCategories()
        {
            var conn = db.GetConnection();
            conn.Open();
            string query = "SELECT CategoryName FROM Categories";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            SqliteDataReader reader = cmd.ExecuteReader();
            comboBox1.Items.Clear();
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["CategoryName"].ToString());
            }
            conn.Close();
        }

        private void LoadItems()
        {
            var conn = db.GetConnection();
            conn.Open();
            string query = "SELECT Id, ItemName, Category, Price, Stock, Manufacturer FROM Items";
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
                MessageBox.Show("Item Name bharo!");
                return;
            }

            var conn = db.GetConnection();
            conn.Open();
            string query = "INSERT INTO Items (ItemName, Category, Price, Stock, Manufacturer) VALUES (@name, @cat, @price, @stock, @manu)";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", maskedTextBox1.Text.Trim());
            cmd.Parameters.AddWithValue("@cat", comboBox1.Text);
            cmd.Parameters.AddWithValue("@price", maskedTextBox3.Text.Trim());
            cmd.Parameters.AddWithValue("@stock", maskedTextBox2.Text.Trim());
            cmd.Parameters.AddWithValue("@manu", maskedTextBox5.Text.Trim());
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Item Add Ho Gaya!");
            ClearFields();
            LoadItems();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pehle koi item select karo!");
                return;
            }

            var conn = db.GetConnection();
            conn.Open();
            string query = "UPDATE Items SET ItemName=@name, Category=@cat, Price=@price, Stock=@stock, Manufacturer=@manu WHERE Id=@id";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", maskedTextBox1.Text.Trim());
            cmd.Parameters.AddWithValue("@cat", comboBox1.Text);
            cmd.Parameters.AddWithValue("@price", maskedTextBox3.Text.Trim());
            cmd.Parameters.AddWithValue("@stock", maskedTextBox2.Text.Trim());
            cmd.Parameters.AddWithValue("@manu", maskedTextBox5.Text.Trim());
            cmd.Parameters.AddWithValue("@id", selectedId);
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Item Update Ho Gaya!");
            ClearFields();
            LoadItems();
            selectedId = -1;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pehle koi item select karo!");
                return;
            }

            DialogResult result = MessageBox.Show("Delete karna chahte hain?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                var conn = db.GetConnection();
                conn.Open();
                string query = "DELETE FROM Items WHERE Id=@id";
                SqliteCommand cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Item Delete Ho Gaya!");
                ClearFields();
                LoadItems();
                selectedId = -1;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                maskedTextBox1.Text = row.Cells["ItemName"].Value.ToString();
                comboBox1.Text = row.Cells["Category"].Value.ToString();
                maskedTextBox3.Text = row.Cells["Price"].Value.ToString();
                maskedTextBox2.Text = row.Cells["Stock"].Value.ToString();
                maskedTextBox5.Text = row.Cells["Manufacturer"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            maskedTextBox1.Text = "";
            comboBox1.SelectedIndex = -1;
            maskedTextBox3.Text = "";
            maskedTextBox2.Text = "";
            maskedTextBox5.Text = "";
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Catgories catForm = new Catgories();
            catForm.Show();
            this.Hide();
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

        private void label6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Dashboard Coming Soon! ");
        }
    }
}
