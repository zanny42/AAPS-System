using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace AAPS
{
    public class Passenger
    {
        // ── Attributes ──────────────────────────────────────
        public string PassengerID { get; set; }
        public string PassengerName { get; set; }
        public string PassengerPassport { get; set; }
        public string PassengerSeat { get; set; }
        public DateTime BoardingTime { get; set; }
        // ────────────────────────────────────────────────────

        // Extra fields needed to link passenger to a flight
        public string FlightNo { get; set; }
        public bool CheckedIn { get; set; }


        public bool Register()
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "INSERT INTO passengers (passenger_id, passenger_name, passenger_passport, flight_no) " +
                         "VALUES (@id, @name, @passport, @fn)";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", PassengerID);
            cmd.Parameters.AddWithValue("@name", PassengerName);
            cmd.Parameters.AddWithValue("@passport", PassengerPassport);
            cmd.Parameters.AddWithValue("@fn", FlightNo);

            int rowsAffected = cmd.ExecuteNonQuery();

            conn.Close();

            if (rowsAffected > 0)
            {
                return true;
            }

            return false;
        }
        public static bool DeletePassenger(string passengerID)
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "DELETE FROM passengers WHERE passenger_id = @id";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", passengerID);

            int rowsAffected = cmd.ExecuteNonQuery();

            conn.Close();

            if (rowsAffected > 0)
            {
                return true;
            }

            return false;
        }
        public bool UpdatePassenger()
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            // Update name, passport, seat and flight — ID cannot be changed
            string sql = "UPDATE passengers " +
                         "SET passenger_name     = @name,     " +
                         "    passenger_passport = @passport, " +
                         "    passenger_seat     = @seat,     " +
                         "    flight_no          = @fn        " +
                         "WHERE passenger_id = @id";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@name", PassengerName);
            cmd.Parameters.AddWithValue("@passport", PassengerPassport);
            cmd.Parameters.AddWithValue("@seat", PassengerSeat);
            cmd.Parameters.AddWithValue("@fn", FlightNo);
            cmd.Parameters.AddWithValue("@id", PassengerID);

            int rowsAffected = cmd.ExecuteNonQuery();

            conn.Close();

            if (rowsAffected > 0)
            {
                return true;
            }

            return false;
        }
        public bool CheckIn(string seat, DateTime boardingTime)
        {
            // Save values into this passenger object
            PassengerSeat = seat;
            BoardingTime = boardingTime;
            CheckedIn = true;

            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "UPDATE passengers " +
                         "SET passenger_seat = @seat, " +
                         "    boarding_time  = @bt,   " +
                         "    checked_in     = 1      " +
                         "WHERE passenger_id = @id";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@seat", PassengerSeat);
            cmd.Parameters.AddWithValue("@bt", BoardingTime);
            cmd.Parameters.AddWithValue("@id", PassengerID);

            int rowsAffected = cmd.ExecuteNonQuery();

            conn.Close();

            if (rowsAffected > 0)
            {
                return true;
            }

            return false;
        }


        public static Passenger FindByPassport(string passport)
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "SELECT * FROM passengers WHERE passenger_passport = @pp";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@pp", passport);

            MySqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                Passenger p = new Passenger();

                p.PassengerID = reader["passenger_id"].ToString();
                p.PassengerName = reader["passenger_name"].ToString();
                p.PassengerPassport = reader["passenger_passport"].ToString();
                p.PassengerSeat = reader["passenger_seat"].ToString();
                p.FlightNo = reader["flight_no"].ToString();
                p.CheckedIn = Convert.ToBoolean(reader["checked_in"]);

                // Only load boarding time if it is not empty in the database
                if (reader["boarding_time"] != DBNull.Value)
                {
                    p.BoardingTime = Convert.ToDateTime(reader["boarding_time"]);
                }

                conn.Close();

                return p;
            }

            conn.Close();

            return null;
        }


        public static DataTable GetAllPassengers()
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "SELECT " +
                         "passenger_id                  AS 'Passenger ID',  " +
                         "passenger_name                AS 'Name',          " +
                         "passenger_passport            AS 'Passport',      " +
                         "passenger_seat                AS 'Seat',          " +
                         "boarding_time                 AS 'Boarding Time', " +
                         "flight_no                     AS 'Flight',        " +
                         "IF(checked_in = 1,'Yes','No') AS 'Checked In'     " +
                         "FROM passengers";

            MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            conn.Close();

            return dt;
        }


        public static string GenerateID()
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "SELECT COUNT(*) FROM passengers";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            // Add 1 to count so the next ID is always new
            // D4 pads with zeros → 1 becomes 0001
            string newID = "PAX" + (count + 1).ToString("D4");

            return newID;
        }
    }
}