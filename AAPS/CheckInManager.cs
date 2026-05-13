using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace AAPS
{
    public class CheckInManager
    {
        // ── Attributes ──────────────────────────────────────
        public List<string> FlightList { get; set; }
        public List<string> PassengerDatabase { get; set; }
        // ────────────────────────────────────────────────────


        public CheckInManager()
        {
            FlightList = new List<string>();
            PassengerDatabase = new List<string>();
        }


        public void LoadFlights()
        {
            FlightList.Clear();

            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "SELECT flight_no FROM flights";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            MySqlDataReader reader = cmd.ExecuteReader();

            // Read every row and add the flight number to the list
            while (reader.Read())
            {
                string flightNo = reader["flight_no"].ToString();
                FlightList.Add(flightNo);
            }

            conn.Close();
        }


        public void LoadPassengers()
        {
            PassengerDatabase.Clear();

            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "SELECT passenger_id FROM passengers";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string passengerID = reader["passenger_id"].ToString();
                PassengerDatabase.Add(passengerID);
            }

            conn.Close();
        }


        public string PerformCheckIn(string passport, string flightNo, string seat)
        {
            // Step 1 — Search for the passenger using their passport
            Passenger passenger = Passenger.FindByPassport(passport);

            // If no passenger was found, stop here
            if (passenger == null)
            {
                return "No passenger found with that passport number.";
            }

            // Step 2 — Make sure the passenger is booked on this flight
            if (passenger.FlightNo != flightNo)
            {
                return "This passenger is not booked on flight " + flightNo;
            }

            // Step 3 — Make sure they have not already checked in
            if (passenger.CheckedIn == true)
            {
                return "Passenger has already checked in. Their seat is: " + passenger.PassengerSeat;
            }

            // Step 4 — Load the flight to get the departure time
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "SELECT * FROM flights WHERE flight_no = @fn";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@fn", flightNo);

            MySqlDataReader reader = cmd.ExecuteReader();

            // If the flight was not found, stop here
            if (!reader.Read())
            {
                conn.Close();
                return "Flight " + flightNo + " was not found in the database.";
            }

            // Read the departure time from the database
            DateTime departureTime = Convert.ToDateTime(reader["flight_time"]);

            conn.Close();

            // Step 5 — Boarding time is 2 hours before departure
            DateTime boardingTime = departureTime.AddHours(-2);

            // Step 6 — Save the check-in to the database
            bool success = passenger.CheckIn(seat, boardingTime);

            if (success)
            {
                return "OK";
            }

            return "Check-in failed. Please try again.";
        }
    }
}