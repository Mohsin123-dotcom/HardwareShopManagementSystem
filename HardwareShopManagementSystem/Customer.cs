using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace HardwareShopManagementSystem
{
    public partial class Customer : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        int selectedId = -1;

        public Customer()
        {
            InitializeComponent();
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            var conn = db.GetConnection();
            conn.Open();
            string query = "SELECT * FROM Customers";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            SqliteDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            conn.Close();
            dataGridView1.DataSource = dt;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (maskedTextBox1.Text.Trim() == "")
            {
                MessageBox.Show("Item Name bharo!");
                return;
            }

            var conn = db.GetConnection();
            conn.Open();
            string query = "INSERT INTO Customers (ItemName, Gender, Price) VALUES (@name, @gender, @price)";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", maskedTextBox1.Text.Trim());
            cmd.Parameters.AddWithValue("@gender", comboBox1.Text);
            cmd.Parameters.AddWithValue("@price", maskedTextBox3.Text.Trim());
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Customer Add Ho Gaya!");
            ClearFields();
            LoadCustomers();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pehle koi customer select karo!");
                return;
            }

            var conn = db.GetConnection();
            conn.Open();
            string query = "UPDATE Customers SET ItemName=@name, Gender=@gender, Price=@price WHERE Id=@id";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", maskedTextBox1.Text.Trim());
            cmd.Parameters.AddWithValue("@gender", comboBox1.Text);
            cmd.Parameters.AddWithValue("@price", maskedTextBox3.Text.Trim());
            cmd.Parameters.AddWithValue("@id", selectedId);
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Customer Update Ho Gaya!");
            ClearFields();
            LoadCustomers();
            selectedId = -1;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Pehle koi customer select karo!");
                return;
            }

            DialogResult result = MessageBox.Show("Delete karna chahte hain?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                var conn = db.GetConnection();
                conn.Open();
                string query = "DELETE FROM Customers WHERE Id=@id";
                SqliteCommand cmd = new SqliteCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Customer Delete Ho Gaya!");
                ClearFields();
                LoadCustomers();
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
                comboBox1.Text = row.Cells["Gender"].Value.ToString();
                maskedTextBox3.Text = row.Cells["Price"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            maskedTextBox1.Text = "";
            comboBox1.SelectedIndex = -1;
            maskedTextBox3.Text = "";
        }
        private void label7_Click(object sender, EventArgs e)
        {
            items itemForm = new items();
            itemForm.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Catgories catForm = new Catgories();
            catForm.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            // Already Customer form hai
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
