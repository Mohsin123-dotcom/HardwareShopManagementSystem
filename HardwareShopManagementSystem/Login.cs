using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace HardwareShopManagementSystem
{
    public partial class Login : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            db.CreateTables();
            InsertDefaultUser();
        }

        private void InsertDefaultUser()
        {
            var conn = db.GetConnection();
            conn.Open();

            // Pehle delete karo purana data
            string delete = "DELETE FROM Users";
            SqliteCommand deleteCmd = new SqliteCommand(delete, conn);
            deleteCmd.ExecuteNonQuery();

            // Phir insert karo
            string insert = "INSERT INTO Users (Username, Password) VALUES ('admin', '1234')";
            SqliteCommand insertCmd = new SqliteCommand(insert, conn);
            insertCmd.ExecuteNonQuery();

            conn.Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string username = maskedTextBox1.Text.Trim();
            string password = maskedTextBox2.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Username aur Password dono bharo!");
                return;
            }

            var conn = db.GetConnection();
            conn.Open();
            string query = "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);
            long result = (long)cmd.ExecuteScalar();
            conn.Close();

            if (result > 0)
            {
                MessageBox.Show("Login Successful!");
                items itemForm = new items();
                itemForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Wrong Username or Password!");
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            maskedTextBox1.Text = "";
            maskedTextBox2.Text = "";
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}