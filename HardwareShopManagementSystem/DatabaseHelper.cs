using Microsoft.Data.Sqlite;
using System.Data;

namespace HardwareShopManagementSystem
{
    public class DatabaseHelper
    {
        private string connectionString = "Data Source=HardwareShop.db";

        public SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        public void CreateTables()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL,
                        Password TEXT NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS Categories (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        CategoryName TEXT NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS Items (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ItemName TEXT NOT NULL,
                        Category TEXT,
                        Price REAL,
                        Stock INTEGER,
                        Manufacturer TEXT
                    );
                    CREATE TABLE IF NOT EXISTS Customers (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ItemName TEXT,
                        Gender TEXT,
                        Price REAL
                    );
                    CREATE TABLE IF NOT EXISTS Billing (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ItemName TEXT,
                        Category TEXT,
                        Manufacturer TEXT,
                        Price REAL,
                        PaymentMode TEXT,
                        BillDate TEXT
                    );";

                SqliteCommand cmd = new SqliteCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }
    }
}