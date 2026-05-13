using System;
using MySql.Data.MySqlClient;

namespace AAPS
{
    public class Admin
    {
        public string AdminID { get; set; }
        public string Password { get; set; }

        // FIX: Add this explicit constructor
        public Admin()
        {
        }

        public bool Login(string adminId, string password)
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();

            string sql = "SELECT COUNT(*) FROM admins WHERE admin_id = @id AND password = @pw";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", adminId);
            cmd.Parameters.AddWithValue("@pw", password);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            conn.Close();

            if (count == 1)
            {
                AdminID = adminId;
                Password = password;
                return true;
            }
            return false;
        }
    }
}