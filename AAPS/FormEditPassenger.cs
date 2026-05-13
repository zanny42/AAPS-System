using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace AAPS
{
    public partial class FormEditPassenger : Form
    {
        public FormEditPassenger(string passengerID, string passengerName,
                                 string passengerPassport, string passengerSeat,
                                 string flightNo)
        {
            InitializeComponent();

            // Load flights into the dropdown first
            LoadFlights();

            // Fill all fields with the existing passenger data
            txtID.Text = passengerID;
            txtName.Text = passengerName;
            txtPassport.Text = passengerPassport;
            txtSeat.Text = passengerSeat;

            // Select the correct flight in the dropdown
            for (int i = 0; i < cmbFlight.Items.Count; i++)
            {
                string item = cmbFlight.Items[i].ToString();

                if (item.StartsWith(flightNo))
                {
                    cmbFlight.SelectedIndex = i;
                    break;
                }
            }
        }

        private void LoadFlights()
        {
            cmbFlight.Items.Clear();

            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";

            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string sql = "SELECT flight_no, origin, destination FROM flights";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string flightNo = reader["flight_no"].ToString();
                string origin = reader["origin"].ToString();
                string destination = reader["destination"].ToString();

                cmbFlight.Items.Add(flightNo + " | " + origin + " → " + destination);
            }

            conn.Close();

            if (cmbFlight.Items.Count > 0)
            {
                cmbFlight.SelectedIndex = 0;
            }
        }

        private void btnSavePassenger_Click(object sender, EventArgs e)
        {
            // Step 1 — Read the updated values
            string passengerID = txtID.Text.Trim();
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

            // Step 3 — Get the flight number from the dropdown
            string selectedFlight = cmbFlight.SelectedItem.ToString();
            string flightNo = selectedFlight.Split(' ')[0];

            // Step 4 — Create a Passenger object with the updated values
            Passenger updatedPassenger = new Passenger();
            updatedPassenger.PassengerID = passengerID;
            updatedPassenger.PassengerName = name;
            updatedPassenger.PassengerPassport = passport.ToUpper();
            updatedPassenger.PassengerSeat = seat;
            updatedPassenger.FlightNo = flightNo;

            // Step 5 — Save to the database
            bool saved = updatedPassenger.UpdatePassenger();

            if (saved == true)
            {
                MessageBox.Show(
                    "Passenger " + name + " has been updated successfully.",
                    "Passenger Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Could not update the passenger. Try again.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSavePassenger_Click_1(object sender, EventArgs e)
        {
            // Step 1 — Read the updated values
            string passengerID = txtID.Text.Trim();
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

            // Step 3 — Get the flight number from the dropdown
            string selectedFlight = cmbFlight.SelectedItem.ToString();
            string flightNo = selectedFlight.Split(' ')[0];

            // Step 4 — Create a Passenger object with the updated values
            Passenger updatedPassenger = new Passenger();
            updatedPassenger.PassengerID = passengerID;
            updatedPassenger.PassengerName = name;
            updatedPassenger.PassengerPassport = passport.ToUpper();
            updatedPassenger.PassengerSeat = seat;
            updatedPassenger.FlightNo = flightNo;

            // Step 5 — Save to the database
            bool saved = updatedPassenger.UpdatePassenger();

            if (saved == true)
            {
                MessageBox.Show(
                    "Passenger " + name + " has been updated successfully.",
                    "Passenger Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Could not update the passenger. Try again.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}