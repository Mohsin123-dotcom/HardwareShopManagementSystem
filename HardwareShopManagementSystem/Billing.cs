using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace HardwareShopManagementSystem
{
    public partial class Billing : Form
    {
        DatabaseHelper db = new DatabaseHelper();
        decimal totalBill = 0;
        Label billLabel;

        public Billing()
        {
            InitializeComponent();
        }

        private void Billing_Load(object sender, EventArgs e)
        {
            LoadCategories();

            // groupBox1 mein label add karo
            billLabel = new Label();
            billLabel.AutoSize = false;
            billLabel.Dock = DockStyle.Fill;
            billLabel.Font = new System.Drawing.Font("Verdana", 10F);
            billLabel.Text = "";
            groupBox1.Controls.Add(billLabel);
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

        private string GetPaymentMode()
        {
            if (radioButton1.Checked) return "Cash";
            if (radioButton3.Checked) return "Card";
            if (radioButton2.Checked) return "Mobile";
            return "Cash";
        }

        private void RefreshItemsList()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Item");
            dt.Columns.Add("Price");

            var conn = db.GetConnection();
            conn.Open();
            string query = "SELECT ItemName, Price FROM Billing ORDER BY Id DESC";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            SqliteDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dt.Rows.Add(reader["ItemName"].ToString(), "Rs." + reader["Price"].ToString());
            }
            conn.Close();

            dataGridView2.DataSource = dt;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void RefreshClientBill()
        {
            var conn = db.GetConnection();
            conn.Open();
            string query = "SELECT ItemName, Price FROM Billing ORDER BY Id DESC";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            SqliteDataReader reader = cmd.ExecuteReader();
            totalBill = 0;
            string billText = "===== Client Bill =====\n\n";
            while (reader.Read())
            {
                decimal price = Convert.ToDecimal(reader["Price"]);
                totalBill += price;
                billText += reader["ItemName"].ToString() + " - Rs." + price + "\n";
            }
            conn.Close();

            billText += "\n----------------------\n";
            billText += "Total: Rs." + totalBill + "\n";
            billText += "Payment: " + GetPaymentMode();

            billLabel.Text = billText;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (maskedTextBox1.Text.Trim() == "")
            {
                MessageBox.Show("Item Name bharo!");
                return;
            }

            if (maskedTextBox3.Text.Trim() == "")
            {
                MessageBox.Show("Price bharo!");
                return;
            }

            decimal price = 0;
            if (!decimal.TryParse(maskedTextBox3.Text.Trim(), out price))
            {
                MessageBox.Show("Price sahi likho!");
                return;
            }

            var conn = db.GetConnection();
            conn.Open();
            string query = "INSERT INTO Billing (ItemName, Category, Manufacturer, Price, PaymentMode, BillDate) VALUES (@item, @cat, @manu, @price, @pay, @date)";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@item", maskedTextBox1.Text.Trim());
            cmd.Parameters.AddWithValue("@cat", comboBox1.Text);
            cmd.Parameters.AddWithValue("@manu", maskedTextBox5.Text.Trim());
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@pay", GetPaymentMode());
            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Item Bill Mein Add Ho Gaya!");
            maskedTextBox1.Text = "";
            comboBox1.SelectedIndex = -1;
            maskedTextBox5.Text = "";
            maskedTextBox3.Text = "";

            RefreshItemsList();
            RefreshClientBill();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            maskedTextBox1.Text = "";
            comboBox1.SelectedIndex = -1;
            maskedTextBox5.Text = "";
            maskedTextBox3.Text = "";
            radioButton1.Checked = true;
            totalBill = 0;

            var conn = db.GetConnection();
            conn.Open();
            string query = "DELETE FROM Billing";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.ExecuteNonQuery();
            conn.Close();

            dataGridView2.DataSource = null;
            billLabel.Text = "";

            MessageBox.Show("Bill Reset Ho Gaya!");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (totalBill == 0)
            {
                MessageBox.Show("Pehle koi item add karo!");
                return;
            }

            string billText = "===== Hardware Shop =====\n\n";
            billText += billLabel.Text;

            MessageBox.Show(billText, "Print Bill");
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
            Customer customerForm = new Customer();
            customerForm.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Already Billing form hai
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }
    }
}
