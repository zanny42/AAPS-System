using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace AAPS
{
    public partial class FormAddPassenger : Form
    {
        public FormAddPassenger()
        {
            InitializeComponent();

            // Load all flights into the dropdown when the form opens
            LoadFlights();
        }

        private void LoadFlights()
        {
            // Clear the dropdown first
            cmbFlight.Items.Clear();

            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "SELECT flight_no, origin, destination FROM flights";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            MySqlDataReader reader = cmd.ExecuteReader();

            // Add each flight to the dropdown as "EK001 | Dubai → London"
            while (reader.Read())
            {
                string flightNo = reader["flight_no"].ToString();
                string origin = reader["origin"].ToString();
                string destination = reader["destination"].ToString();

                cmbFlight.Items.Add(flightNo + " | " + origin + " → " + destination);
            }

            conn.Close();

            // Select the first flight by default
            if (cmbFlight.Items.Count > 0)
            {
                cmbFlight.SelectedIndex = 0;
            }
        }

        private void btnSavePassenger_Click(object sender, EventArgs e)
        {
            // Step 1 — Read what the user typed
            string name = txtName.Text.Trim();
            string passport = txtPassport.Text.Trim();
            string seat = txtSeat.Text.Trim();

            // Step 2 — Validate required fields
            if (name == "")
            {
                MessageBox.Show(
                    "Please enter the Passenger Name.",
                    "Missing Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (passport == "")
            {
                MessageBox.Show(
                    "Please enter the Passport Number.",
                    "Missing Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (cmbFlight.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a Flight.",
                    "Missing Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Step 3 — Get just the flight number from the dropdown
            // The dropdown shows "EK001 | Dubai → London"
            // We only need "EK001" which is before the first space
            string selectedFlight = cmbFlight.SelectedItem.ToString();
            string flightNo = selectedFlight.Split(' ')[0];

            // Step 4 — Create a Passenger object and fill its attributes
            Passenger newPassenger = new Passenger();
            newPassenger.PassengerID = Passenger.GenerateID();
            newPassenger.PassengerName = name;
            newPassenger.PassengerPassport = passport.ToUpper();
            newPassenger.PassengerSeat = seat;
            newPassenger.FlightNo = flightNo;

            // Step 5 — Save to the database
            bool saved = newPassenger.Register();

            if (saved == true)
            {
                MessageBox.Show(
                    "Passenger " + name + " has been added successfully.\n" +
                    "Passenger ID: " + newPassenger.PassengerID,
                    "Passenger Added",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Could not save the passenger.\nThe passport number may already exist.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}