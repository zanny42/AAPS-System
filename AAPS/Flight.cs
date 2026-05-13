using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace AAPS
{
    public class Flight
    {
        // ── Attributes ──────────────────────────────────────
        public string FlightNo { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime Time { get; set; }
        public int MaxSeats { get; set; }
        public string ConnectingFlights { get; set; }
        // ────────────────────────────────────────────────────


        public bool AddFlight()
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "INSERT INTO flights (flight_no, origin, destination, flight_time, max_seats, connecting_flights) " +
                         "VALUES (@fn, @origin, @dest, @time, @seats, @conn)";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@fn", FlightNo);
            cmd.Parameters.AddWithValue("@origin", Origin);
            cmd.Parameters.AddWithValue("@dest", Destination);
            cmd.Parameters.AddWithValue("@time", Time);
            cmd.Parameters.AddWithValue("@seats", MaxSeats);
            cmd.Parameters.AddWithValue("@conn", ConnectingFlights);

            int rowsAffected = cmd.ExecuteNonQuery();

            conn.Close();

            if (rowsAffected > 0)
            {
                return true;
            }

            return false;
        }
        public bool UpdateFlight()
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            // Update every column except flight_no (flight_no is the identifier)
            string sql = "UPDATE flights " +
                         "SET origin             = @origin, " +
                         "    destination        = @dest,   " +
                         "    flight_time        = @time,   " +
                         "    max_seats          = @seats,  " +
                         "    connecting_flights = @conn    " +
                         "WHERE flight_no = @fn";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@origin", Origin);
            cmd.Parameters.AddWithValue("@dest", Destination);
            cmd.Parameters.AddWithValue("@time", Time);
            cmd.Parameters.AddWithValue("@seats", MaxSeats);
            cmd.Parameters.AddWithValue("@conn", ConnectingFlights);
            cmd.Parameters.AddWithValue("@fn", FlightNo);

            int rowsAffected = cmd.ExecuteNonQuery();

            conn.Close();

            if (rowsAffected > 0)
            {
                return true;
            }

            return false;
        }

        public static bool DeleteFlight(string flightNo)
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "DELETE FROM flights WHERE flight_no = @fn";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@fn", flightNo);

            int rowsAffected = cmd.ExecuteNonQuery();

            conn.Close();

            if (rowsAffected > 0)
            {
                return true;
            }

            return false;
        }


        public static DataTable GetAllFlights()
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "SELECT " +
                         "flight_no          AS 'Flight No',          " +
                         "origin             AS 'From',               " +
                         "destination        AS 'To',                 " +
                         "flight_time        AS 'Time',               " +
                         "max_seats          AS 'Max Seats',          " +
                         "connecting_flights AS 'Connecting Flights'  " +
                         "FROM flights";

            MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            conn.Close();

            return dt;
        }
    }
}