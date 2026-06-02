using Microsoft.Data.Sqlite;
using SQLitePCL;
using System;
using System.Windows.Forms;

namespace HardwareShopManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            raw.SetProvider(new SQLite3Provider_e_sqlite3());
            ApplicationConfiguration.Initialize();
            Application.Run(new Login());
        }
    }
}