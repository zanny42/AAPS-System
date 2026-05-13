using System;
using System.Windows.Forms;

namespace AAPS
{
    public partial class FormAddFlight : Form
    {
        public FormAddFlight()
        {
            InitializeComponent();
        }

        private void btnSaveFlight_Click(object sender, EventArgs e)
        {
            // Step 1 — Read what the user typed
            string flightNo = txtFlightNo.Text.Trim();
            string origin = txtOrigin.Text.Trim();
            string destination = txtDestination.Text.Trim();
            DateTime time = dtpTime.Value;
            int maxSeats = (int)nudMaxSeats.Value;
            string connectingFlights = txtConnecting.Text.Trim();

            // Step 2 — Make sure required fields are not empty
            if (flightNo == "")
            {
                MessageBox.Show(
                    "Please enter a Flight Number.",
                    "Missing Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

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

            // Step 3 — Create a Flight object and fill its attributes
            Flight newFlight = new Flight();
            newFlight.FlightNo = flightNo.ToUpper();
            newFlight.Origin = origin;
            newFlight.Destination = destination;
            newFlight.Time = time;
            newFlight.MaxSeats = maxSeats;
            newFlight.ConnectingFlights = connectingFlights;

            // Step 4 — Save to the database
            bool saved = newFlight.AddFlight();

            if (saved == true)
            {
                MessageBox.Show(
                    "Flight " + newFlight.FlightNo + " from " + newFlight.Origin +
                    " to " + newFlight.Destination + " has been added successfully.",
                    "Flight Added",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Could not save the flight. The Flight Number may already exist.",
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