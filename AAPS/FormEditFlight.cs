using System;
using System.Windows.Forms;

namespace AAPS
{
    public partial class FormEditFlight : Form
    {
        public FormEditFlight(string flightNo, string origin, string destination,
                              DateTime time, int maxSeats, string connectingFlights)
        {
            InitializeComponent();

            // Fill all the fields with the existing flight data
            txtFlightNo.Text = flightNo;
            txtOrigin.Text = origin;
            txtDestination.Text = destination;
            dtpTime.Value = time;
            nudMaxSeats.Value = maxSeats;
            txtConnecting.Text = connectingFlights;
        }

        private void btnSaveFlight_Click(object sender, EventArgs e)
        {
            // Step 1 — Read the updated values
            string flightNo = txtFlightNo.Text.Trim();
            string origin = txtOrigin.Text.Trim();
            string destination = txtDestination.Text.Trim();
            DateTime time = dtpTime.Value;
            int maxSeats = (int)nudMaxSeats.Value;
            string connectingFlights = txtConnecting.Text.Trim();

            // Step 2 — Validate required fields
            if (origin == "")
            {
                MessageBox.Show(
                    "Please enter the Departure Airport.",
                    "Missing Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (destination == "")
            {
                MessageBox.Show(
                    "Please enter a Destination.",
                    "Missing Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Step 3 — Create a Flight object with the updated values
            Flight updatedFlight = new Flight();
            updatedFlight.FlightNo = flightNo;
            updatedFlight.Origin = origin;
            updatedFlight.Destination = destination;
            updatedFlight.Time = time;
            updatedFlight.MaxSeats = maxSeats;
            updatedFlight.ConnectingFlights = connectingFlights;

            // Step 4 — Save the update to the database
            bool saved = updatedFlight.UpdateFlight();

            if (saved == true)
            {
                MessageBox.Show(
                    "Flight " + flightNo + " has been updated successfully.",
                    "Flight Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Could not update the flight. Try again.",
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