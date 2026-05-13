using MySql.Data.MySqlClient;

namespace AAPS
{
    public static class DatabaseHelper
    {
        // Test if the database is reachable before the app opens
        public static bool TestConnection()
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                // Try to open the connection
                conn.Open();

                // If it opened successfully, close it and return true
                conn.Close();

                return true;
            }
            catch
            {
                // If anything went wrong (XAMPP not running etc), return false
                return false;
            }
        }
    }
}