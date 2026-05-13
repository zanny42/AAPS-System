using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace AAPS
{
    public partial class FormMain : Form
    {
        // Store the logged in admin
        private Admin loggedInAdmin;

        public FormMain(Admin admin)
        {
            InitializeComponent();

            // Save the admin that logged in
            loggedInAdmin = admin;

            // Show the admin ID in the sidebar
            lblAdminName.Text = "Welcome, " + loggedInAdmin.AdminID;

            // Show the dashboard when the form first opens
            ShowDashboard();
        }


        // ── DASHBOARD ────────────────────────────────────────

        private void ShowDashboard()
        {
            lblPageTitle.Text = "Dashboard";
            HighlightButton(btnDashboard);
            panelContent.Controls.Clear();

            // ── Stat Card 1: Total Flights ──
            Label lblFlightsTitle = new Label();
            lblFlightsTitle.Text = "Total Flights";
            lblFlightsTitle.Font = new Font("Segoe UI", 9);
            lblFlightsTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblFlightsTitle.AutoSize = true;
            lblFlightsTitle.Location = new Point(14, 14);

            Label lblFlightsVal = new Label();
            lblFlightsVal.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblFlightsVal.ForeColor = Color.FromArgb(30, 42, 58);
            lblFlightsVal.AutoSize = true;
            lblFlightsVal.Location = new Point(14, 36);
            lblFlightsVal.Text = GetCount("SELECT COUNT(*) FROM flights").ToString();

            Panel cardFlights = new Panel();
            cardFlights.BackColor = Color.White;
            cardFlights.Size = new Size(180, 90);
            cardFlights.Location = new Point(20, 20);
            cardFlights.Controls.Add(lblFlightsTitle);
            cardFlights.Controls.Add(lblFlightsVal);

            // ── Stat Card 2: Total Passengers ──
            Label lblPassTitle = new Label();
            lblPassTitle.Text = "Total Passengers";
            lblPassTitle.Font = new Font("Segoe UI", 9);
            lblPassTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPassTitle.AutoSize = true;
            lblPassTitle.Location = new Point(14, 14);

            Label lblPassVal = new Label();
            lblPassVal.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblPassVal.ForeColor = Color.FromArgb(30, 42, 58);
            lblPassVal.AutoSize = true;
            lblPassVal.Location = new Point(14, 36);
            lblPassVal.Text = GetCount("SELECT COUNT(*) FROM passengers").ToString();

            Panel cardPass = new Panel();
            cardPass.BackColor = Color.White;
            cardPass.Size = new Size(180, 90);
            cardPass.Location = new Point(220, 20);
            cardPass.Controls.Add(lblPassTitle);
            cardPass.Controls.Add(lblPassVal);

            // ── Stat Card 3: Checked In ──
            Label lblCheckedTitle = new Label();
            lblCheckedTitle.Text = "Checked In";
            lblCheckedTitle.Font = new Font("Segoe UI", 9);
            lblCheckedTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblCheckedTitle.AutoSize = true;
            lblCheckedTitle.Location = new Point(14, 14);

            Label lblCheckedVal = new Label();
            lblCheckedVal.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblCheckedVal.ForeColor = Color.FromArgb(30, 42, 58);
            lblCheckedVal.AutoSize = true;
            lblCheckedVal.Location = new Point(14, 36);
            lblCheckedVal.Text = GetCount("SELECT COUNT(*) FROM passengers WHERE checked_in = 1").ToString();

            Panel cardChecked = new Panel();
            cardChecked.BackColor = Color.White;
            cardChecked.Size = new Size(180, 90);
            cardChecked.Location = new Point(420, 20);
            cardChecked.Controls.Add(lblCheckedTitle);
            cardChecked.Controls.Add(lblCheckedVal);

            // ── Stat Card 4: Pending ──
            Label lblPendingTitle = new Label();
            lblPendingTitle.Text = "Pending Check-In";
            lblPendingTitle.Font = new Font("Segoe UI", 9);
            lblPendingTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPendingTitle.AutoSize = true;
            lblPendingTitle.Location = new Point(14, 14);

            Label lblPendingVal = new Label();
            lblPendingVal.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblPendingVal.ForeColor = Color.FromArgb(30, 42, 58);
            lblPendingVal.AutoSize = true;
            lblPendingVal.Location = new Point(14, 36);
            lblPendingVal.Text = GetCount("SELECT COUNT(*) FROM passengers WHERE checked_in = 0").ToString();

            Panel cardPending = new Panel();
            cardPending.BackColor = Color.White;
            cardPending.Size = new Size(180, 90);
            cardPending.Location = new Point(620, 20);
            cardPending.Controls.Add(lblPendingTitle);
            cardPending.Controls.Add(lblPendingVal);

            panelContent.Controls.Add(cardFlights);
            panelContent.Controls.Add(cardPass);
            panelContent.Controls.Add(cardChecked);
            panelContent.Controls.Add(cardPending);
        }


        // Helper: run a COUNT query and return the number
        private int GetCount(string sql)
        {
            string connStr = "Server=localhost;Port=3306;Database=aaps_db;Uid=root;Pwd=;CharSet=utf8;";
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            conn.Close();
            return count;
        }


        // ── FLIGHTS ──────────────────────────────────────────

        private void btnFlights_Click(object sender, EventArgs e)
        {
            lblPageTitle.Text = "Flights";
            HighlightButton(btnFlights);
            panelContent.Controls.Clear();

            // ── Add Flight Button ──
            Button btnAddFlight = new Button();
            btnAddFlight.Text = "Add Flight";
            btnAddFlight.Size = new Size(120, 35);
            btnAddFlight.Location = new Point(20, 15);
            btnAddFlight.BackColor = Color.FromArgb(29, 78, 216);
            btnAddFlight.ForeColor = Color.White;
            btnAddFlight.FlatStyle = FlatStyle.Flat;
            btnAddFlight.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnAddFlight.Cursor = Cursors.Hand;
            btnAddFlight.FlatAppearance.BorderSize = 0;

            btnAddFlight.Click += delegate
            {
                FormAddFlight addForm = new FormAddFlight();
                addForm.ShowDialog();
                btnFlights_Click(null, null);
            };

            // ── Edit Flight Button ──
            Button btnEditFlight = new Button();
            btnEditFlight.Text = "Edit Flight";
            btnEditFlight.Size = new Size(120, 35);
            btnEditFlight.Location = new Point(155, 15);
            btnEditFlight.BackColor = Color.FromArgb(14, 116, 144);
            btnEditFlight.ForeColor = Color.White;
            btnEditFlight.FlatStyle = FlatStyle.Flat;
            btnEditFlight.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnEditFlight.Cursor = Cursors.Hand;
            btnEditFlight.FlatAppearance.BorderSize = 0;

            // ── Delete Flight Button ──
            Button btnDeleteFlight = new Button();
            btnDeleteFlight.Text = "Delete Flight";
            btnDeleteFlight.Size = new Size(120, 35);
            btnDeleteFlight.Location = new Point(290, 15);
            btnDeleteFlight.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteFlight.ForeColor = Color.White;
            btnDeleteFlight.FlatStyle = FlatStyle.Flat;
            btnDeleteFlight.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnDeleteFlight.Cursor = Cursors.Hand;
            btnDeleteFlight.FlatAppearance.BorderSize = 0;

            // ── Flights DataGridView ──
            DataGridView dgvFlights = new DataGridView();
            dgvFlights.Size = new Size(760, 460);
            dgvFlights.Location = new Point(20, 65);
            dgvFlights.BackgroundColor = Color.White;
            dgvFlights.BorderStyle = BorderStyle.None;
            dgvFlights.RowHeadersVisible = false;
            dgvFlights.AllowUserToAddRows = false;
            dgvFlights.ReadOnly = true;
            dgvFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFlights.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFlights.Font = new Font("Segoe UI", 9);
            dgvFlights.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 42, 58);
            dgvFlights.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFlights.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvFlights.EnableHeadersVisualStyles = false;

            DataTable flightData = Flight.GetAllFlights();
            dgvFlights.DataSource = flightData;

            // ── Wire up Edit button ──
            btnEditFlight.Click += delegate
            {
                if (dgvFlights.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a flight to edit.",
                        "No Flight Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string flightNo = dgvFlights.SelectedRows[0].Cells["Flight No"].Value.ToString();
                string origin = dgvFlights.SelectedRows[0].Cells["From"].Value.ToString();
                string destination = dgvFlights.SelectedRows[0].Cells["To"].Value.ToString();
                DateTime time = Convert.ToDateTime(dgvFlights.SelectedRows[0].Cells["Time"].Value);
                int maxSeats = Convert.ToInt32(dgvFlights.SelectedRows[0].Cells["Max Seats"].Value);
                string connectingFlights = dgvFlights.SelectedRows[0].Cells["Connecting Flights"].Value.ToString();

                FormEditFlight editForm = new FormEditFlight(flightNo, origin, destination, time, maxSeats, connectingFlights);
                editForm.ShowDialog();
                btnFlights_Click(null, null);
            };

            // ── Wire up Delete button ──
            btnDeleteFlight.Click += delegate
            {
                if (dgvFlights.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a flight to delete.",
                        "No Flight Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string flightNo = dgvFlights.SelectedRows[0].Cells["Flight No"].Value.ToString();

                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to delete flight " + flightNo + "?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (answer == DialogResult.Yes)
                {
                    bool deleted = Flight.DeleteFlight(flightNo);

                    if (deleted == true)
                    {
                        MessageBox.Show("Flight " + flightNo + " has been deleted.",
                            "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnFlights_Click(null, null);
                    }
                    else
                    {
                        MessageBox.Show("Could not delete flight. Try again.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            panelContent.Controls.Add(btnAddFlight);
            panelContent.Controls.Add(btnEditFlight);
            panelContent.Controls.Add(btnDeleteFlight);
            panelContent.Controls.Add(dgvFlights);
        }


        // ── PASSENGERS ───────────────────────────────────────

        private void btnPassengers_Click(object sender, EventArgs e)
        {
            lblPageTitle.Text = "Passengers";
            HighlightButton(btnPassengers);
            panelContent.Controls.Clear();

            // ── Add Passenger Button ──
            Button btnAddPassenger = new Button();
            btnAddPassenger.Text = "Add Passenger";
            btnAddPassenger.Size = new Size(130, 35);
            btnAddPassenger.Location = new Point(20, 15);
            btnAddPassenger.BackColor = Color.FromArgb(29, 78, 216);
            btnAddPassenger.ForeColor = Color.White;
            btnAddPassenger.FlatStyle = FlatStyle.Flat;
            btnAddPassenger.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnAddPassenger.Cursor = Cursors.Hand;
            btnAddPassenger.FlatAppearance.BorderSize = 0;

            btnAddPassenger.Click += delegate
            {
                FormAddPassenger addForm = new FormAddPassenger();
                addForm.ShowDialog();
                btnPassengers_Click(null, null);
            };

            // ── Edit Passenger Button ──
            Button btnEditPassenger = new Button();
            btnEditPassenger.Text = "Edit Passenger";
            btnEditPassenger.Size = new Size(130, 35);
            btnEditPassenger.Location = new Point(165, 15);
            btnEditPassenger.BackColor = Color.FromArgb(14, 116, 144);
            btnEditPassenger.ForeColor = Color.White;
            btnEditPassenger.FlatStyle = FlatStyle.Flat;
            btnEditPassenger.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnEditPassenger.Cursor = Cursors.Hand;
            btnEditPassenger.FlatAppearance.BorderSize = 0;

            // ── Delete Passenger Button ──
            Button btnDeletePassenger = new Button();
            btnDeletePassenger.Text = "Delete Passenger";
            btnDeletePassenger.Size = new Size(130, 35);
            btnDeletePassenger.Location = new Point(310, 15);
            btnDeletePassenger.BackColor = Color.FromArgb(220, 38, 38);
            btnDeletePassenger.ForeColor = Color.White;
            btnDeletePassenger.FlatStyle = FlatStyle.Flat;
            btnDeletePassenger.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnDeletePassenger.Cursor = Cursors.Hand;
            btnDeletePassenger.FlatAppearance.BorderSize = 0;

            // ── Passengers DataGridView ──
            DataGridView dgvPassengers = new DataGridView();
            dgvPassengers.Size = new Size(760, 460);
            dgvPassengers.Location = new Point(20, 65);
            dgvPassengers.BackgroundColor = Color.White;
            dgvPassengers.BorderStyle = BorderStyle.None;
            dgvPassengers.RowHeadersVisible = false;
            dgvPassengers.AllowUserToAddRows = false;
            dgvPassengers.ReadOnly = true;
            dgvPassengers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPassengers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPassengers.Font = new Font("Segoe UI", 9);
            dgvPassengers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 42, 58);
            dgvPassengers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPassengers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvPassengers.EnableHeadersVisualStyles = false;

            DataTable passengerData = Passenger.GetAllPassengers();
            dgvPassengers.DataSource = passengerData;

            // ── Wire up Edit button ──
            btnEditPassenger.Click += delegate
            {
                if (dgvPassengers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a passenger to edit.",
                        "No Passenger Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string passengerID = dgvPassengers.SelectedRows[0].Cells["Passenger ID"].Value.ToString();
                string passengerName = dgvPassengers.SelectedRows[0].Cells["Name"].Value.ToString();
                string passengerPassport = dgvPassengers.SelectedRows[0].Cells["Passport"].Value.ToString();
                string passengerSeat = dgvPassengers.SelectedRows[0].Cells["Seat"].Value.ToString();
                string flightNo = dgvPassengers.SelectedRows[0].Cells["Flight"].Value.ToString();

                FormEditPassenger editForm = new FormEditPassenger(
                    passengerID, passengerName, passengerPassport, passengerSeat, flightNo);

                editForm.ShowDialog();
                btnPassengers_Click(null, null);
            };

            // ── Wire up Delete button ──
            btnDeletePassenger.Click += delegate
            {
                if (dgvPassengers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a passenger to delete.",
                        "No Passenger Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string passengerID = dgvPassengers.SelectedRows[0].Cells["Passenger ID"].Value.ToString();
                string passengerName = dgvPassengers.SelectedRows[0].Cells["Name"].Value.ToString();

                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to delete passenger " + passengerName + "?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (answer == DialogResult.Yes)
                {
                    bool deleted = Passenger.DeletePassenger(passengerID);

                    if (deleted == true)
                    {
                        MessageBox.Show(passengerName + " has been deleted.",
                            "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnPassengers_Click(null, null);
                    }
                    else
                    {
                        MessageBox.Show("Could not delete passenger. Try again.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            panelContent.Controls.Add(btnAddPassenger);
            panelContent.Controls.Add(btnEditPassenger);
            panelContent.Controls.Add(btnDeletePassenger);
            panelContent.Controls.Add(dgvPassengers);
        }


        // ── CHECK-IN ─────────────────────────────────────────

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            lblPageTitle.Text = "Check-In";
            HighlightButton(btnCheckIn);
            panelContent.Controls.Clear();

            // ── Passport Number Label ──
            Label lblPassport = new Label();
            lblPassport.Text = "Passport Number";
            lblPassport.Font = new Font("Segoe UI", 9);
            lblPassport.ForeColor = Color.FromArgb(30, 42, 58);
            lblPassport.AutoSize = true;
            lblPassport.Location = new Point(20, 20);

            // ── Passport Number TextBox ──
            TextBox txtPassport = new TextBox();
            txtPassport.Size = new Size(250, 30);
            txtPassport.Location = new Point(20, 42);
            txtPassport.Font = new Font("Segoe UI", 10);

            // ── Flight Number Label ──
            Label lblFlight = new Label();
            lblFlight.Text = "Flight Number";
            lblFlight.Font = new Font("Segoe UI", 9);
            lblFlight.ForeColor = Color.FromArgb(30, 42, 58);
            lblFlight.AutoSize = true;
            lblFlight.Location = new Point(20, 82);

            // ── Flight Number ComboBox ──
            ComboBox cmbFlight = new ComboBox();
            cmbFlight.Size = new Size(250, 30);
            cmbFlight.Location = new Point(20, 104);
            cmbFlight.Font = new Font("Segoe UI", 10);
            cmbFlight.DropDownStyle = ComboBoxStyle.DropDownList;

            // Load all flights into the dropdown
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

            // ── Seat Number Label ──
            Label lblSeat = new Label();
            lblSeat.Text = "Assign Seat Number";
            lblSeat.Font = new Font("Segoe UI", 9);
            lblSeat.ForeColor = Color.FromArgb(30, 42, 58);
            lblSeat.AutoSize = true;
            lblSeat.Location = new Point(20, 144);

            // ── Seat Number TextBox ──
            TextBox txtSeat = new TextBox();
            txtSeat.Size = new Size(250, 30);
            txtSeat.Location = new Point(20, 166);
            txtSeat.Font = new Font("Segoe UI", 10);

            // ── Check-In Button ──
            Button btnDoCheckIn = new Button();
            btnDoCheckIn.Text = "Perform Check-In";
            btnDoCheckIn.Size = new Size(250, 40);
            btnDoCheckIn.Location = new Point(20, 215);
            btnDoCheckIn.BackColor = Color.FromArgb(21, 128, 61);
            btnDoCheckIn.ForeColor = Color.White;
            btnDoCheckIn.FlatStyle = FlatStyle.Flat;
            btnDoCheckIn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnDoCheckIn.Cursor = Cursors.Hand;
            btnDoCheckIn.FlatAppearance.BorderSize = 0;

            // ── Result Panel (boarding pass box) ──
            Panel panelResult = new Panel();
            panelResult.BackColor = Color.White;
            panelResult.Size = new Size(430, 280);
            panelResult.Location = new Point(310, 20);
            panelResult.Visible = false;

            // ── Result Title Label ──
            Label lblResultTitle = new Label();
            lblResultTitle.Text = "Boarding Pass";
            lblResultTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblResultTitle.ForeColor = Color.FromArgb(21, 128, 61);
            lblResultTitle.AutoSize = true;
            lblResultTitle.Location = new Point(14, 14);

            // ── Result details Label ──
            Label lblResultDetails = new Label();
            lblResultDetails.Font = new Font("Segoe UI", 10);
            lblResultDetails.ForeColor = Color.FromArgb(30, 42, 58);
            lblResultDetails.Size = new Size(400, 220);
            lblResultDetails.Location = new Point(14, 48);

            panelResult.Controls.Add(lblResultTitle);
            panelResult.Controls.Add(lblResultDetails);

            // ── Error Label ──
            Label lblError = new Label();
            lblError.Font = new Font("Segoe UI", 9);
            lblError.ForeColor = Color.Red;
            lblError.AutoSize = true;
            lblError.Location = new Point(20, 268);
            lblError.Text = "";

            // ── Wire up Check-In button ──
            btnDoCheckIn.Click += delegate
            {
                // Clear previous messages
                lblError.Text = "";
                panelResult.Visible = false;

                // Step 1 — Read what was entered
                string passport = txtPassport.Text.Trim();
                string seat = txtSeat.Text.Trim().ToUpper();

                // Step 2 — Validate inputs
                if (passport == "")
                {
                    lblError.Text = "Please enter a Passport Number.";
                    return;
                }

                if (cmbFlight.SelectedItem == null)
                {
                    lblError.Text = "Please select a Flight.";
                    return;
                }

                if (seat == "")
                {
                    lblError.Text = "Please enter a Seat Number.";
                    return;
                }

                // Step 3 — Get the flight number from the dropdown
                string selectedFlight = cmbFlight.SelectedItem.ToString();
                string flightNo = selectedFlight.Split(' ')[0];

                // Step 4 — Use CheckInManager to perform the check-in
                CheckInManager manager = new CheckInManager();

                string result = manager.PerformCheckIn(passport, flightNo, seat);

                // Step 5 — Show result
                if (result == "OK")
                {
                    // Load the passenger details to show on the boarding pass
                    Passenger p = Passenger.FindByPassport(passport);

                    // Build the boarding pass text
                    string boardingPass = "";
                    boardingPass += "Passenger ID  :  " + p.PassengerID + "\n\n";
                    boardingPass += "Name          :  " + p.PassengerName + "\n\n";
                    boardingPass += "Passport      :  " + p.PassengerPassport + "\n\n";
                    boardingPass += "Flight        :  " + flightNo + "\n\n";
                    boardingPass += "Seat          :  " + p.PassengerSeat + "\n\n";
                    boardingPass += "Boarding Time :  " + p.BoardingTime.ToString("dd MMM yyyy  HH:mm");

                    lblResultDetails.Text = boardingPass;
                    panelResult.Visible = true;

                    // Clear the input fields ready for the next passenger
                    txtPassport.Clear();
                    txtSeat.Clear();
                }
                else
                {
                    // Show the error message from CheckInManager
                    lblError.Text = result;
                }
            };

            // ── Add everything to the content panel ──
            panelContent.Controls.Add(lblPassport);
            panelContent.Controls.Add(txtPassport);
            panelContent.Controls.Add(lblFlight);
            panelContent.Controls.Add(cmbFlight);
            panelContent.Controls.Add(lblSeat);
            panelContent.Controls.Add(txtSeat);
            panelContent.Controls.Add(btnDoCheckIn);
            panelContent.Controls.Add(lblError);
            panelContent.Controls.Add(panelResult);
        }


        // ── LOGOUT ───────────────────────────────────────────

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                FormLogin loginForm = new FormLogin();
                loginForm.Show();
                this.Close();
            }
        }


        // ── NAVIGATION ───────────────────────────────────────

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }


        // ── HIGHLIGHT ACTIVE SIDEBAR BUTTON ──────────────────

        private void HighlightButton(Button activeButton)
        {
            btnDashboard.BackColor = Color.FromArgb(30, 42, 58);
            btnFlights.BackColor = Color.FromArgb(30, 42, 58);
            btnPassengers.BackColor = Color.FromArgb(30, 42, 58);
            btnCheckIn.BackColor = Color.FromArgb(30, 42, 58);

            activeButton.BackColor = Color.FromArgb(50, 65, 82);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}