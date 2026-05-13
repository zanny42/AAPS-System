namespace AAPS
{
    partial class FormAddFlight
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFlightNo = new Label();
            txtFlightNo = new TextBox();
            lblDestination = new Label();
            txtDestination = new TextBox();
            lblTime = new Label();
            dtpTime = new DateTimePicker();
            lblMaxSeats = new Label();
            nudMaxSeats = new NumericUpDown();
            lblConnecting = new Label();
            txtConnecting = new TextBox();
            btnSaveFlight = new Button();
            btnCancel = new Button();
            lblOrigin = new Label();
            txtOrigin = new TextBox();
            ((System.ComponentModel.ISupportInitialize)nudMaxSeats).BeginInit();
            SuspendLayout();
            // 
            // lblFlightNo
            // 
            lblFlightNo.AutoSize = true;
            lblFlightNo.Location = new Point(30, 30);
            lblFlightNo.Name = "lblFlightNo";
            lblFlightNo.Size = new Size(84, 15);
            lblFlightNo.TabIndex = 0;
            lblFlightNo.Text = "Flight Number";
            // 
            // txtFlightNo
            // 
            txtFlightNo.Location = new Point(30, 52);
            txtFlightNo.Name = "txtFlightNo";
            txtFlightNo.Size = new Size(320, 23);
            txtFlightNo.TabIndex = 1;
            // 
            // lblDestination
            // 
            lblDestination.AutoSize = true;
            lblDestination.Location = new Point(30, 145);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new Size(67, 15);
            lblDestination.TabIndex = 2;
            lblDestination.Text = "Destination";
            // 
            // txtDestination
            // 
            txtDestination.Location = new Point(30, 166);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(320, 23);
            txtDestination.TabIndex = 3;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(30, 195);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(89, 15);
            lblTime.TabIndex = 4;
            lblTime.Text = "Departure Time";
            // 
            // dtpTime
            // 
            dtpTime.Anchor = AnchorStyles.None;
            dtpTime.CustomFormat = "dd/MM/yyyy HH : mm";
            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.Location = new Point(30, 216);
            dtpTime.Name = "dtpTime";
            dtpTime.RightToLeftLayout = true;
            dtpTime.Size = new Size(320, 23);
            dtpTime.TabIndex = 5;
            // 
            // lblMaxSeats
            // 
            lblMaxSeats.AutoSize = true;
            lblMaxSeats.Location = new Point(30, 246);
            lblMaxSeats.Name = "lblMaxSeats";
            lblMaxSeats.Size = new Size(59, 15);
            lblMaxSeats.TabIndex = 6;
            lblMaxSeats.Text = "Max Seats";
            // 
            // nudMaxSeats
            // 
            nudMaxSeats.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudMaxSeats.Location = new Point(30, 269);
            nudMaxSeats.Maximum = new decimal(new int[] { 853, 0, 0, 0 });
            nudMaxSeats.Minimum = new decimal(new int[] { 200, 0, 0, 0 });
            nudMaxSeats.Name = "nudMaxSeats";
            nudMaxSeats.Size = new Size(320, 25);
            nudMaxSeats.TabIndex = 7;
            nudMaxSeats.Value = new decimal(new int[] { 200, 0, 0, 0 });
            // 
            // lblConnecting
            // 
            lblConnecting.AutoSize = true;
            lblConnecting.Location = new Point(30, 297);
            lblConnecting.Name = "lblConnecting";
            lblConnecting.Size = new Size(107, 15);
            lblConnecting.TabIndex = 8;
            lblConnecting.Text = "Connecting Flights";
            // 
            // txtConnecting
            // 
            txtConnecting.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConnecting.Location = new Point(30, 315);
            txtConnecting.Name = "txtConnecting";
            txtConnecting.Size = new Size(320, 25);
            txtConnecting.TabIndex = 9;
            // 
            // btnSaveFlight
            // 
            btnSaveFlight.BackColor = Color.FromArgb(29, 78, 216);
            btnSaveFlight.Cursor = Cursors.Hand;
            btnSaveFlight.FlatAppearance.BorderSize = 0;
            btnSaveFlight.FlatStyle = FlatStyle.Flat;
            btnSaveFlight.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveFlight.ForeColor = SystemColors.Control;
            btnSaveFlight.Location = new Point(30, 361);
            btnSaveFlight.Name = "btnSaveFlight";
            btnSaveFlight.Size = new Size(150, 38);
            btnSaveFlight.TabIndex = 10;
            btnSaveFlight.Text = "Save Flight";
            btnSaveFlight.UseVisualStyleBackColor = false;
            btnSaveFlight.Click += btnSaveFlight_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.None;
            btnCancel.BackColor = Color.FromArgb(29, 78, 216);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = SystemColors.Control;
            btnCancel.Location = new Point(200, 361);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 38);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel ";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // lblOrigin
            // 
            lblOrigin.AutoSize = true;
            lblOrigin.Location = new Point(30, 90);
            lblOrigin.Name = "lblOrigin";
            lblOrigin.Size = new Size(62, 15);
            lblOrigin.TabIndex = 12;
            lblOrigin.Text = "Departure ";
            // 
            // txtOrigin
            // 
            txtOrigin.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOrigin.Location = new Point(30, 110);
            txtOrigin.Name = "txtOrigin";
            txtOrigin.Size = new Size(320, 25);
            txtOrigin.TabIndex = 13;
            // 
            // FormAddFlight
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(384, 411);
            Controls.Add(txtOrigin);
            Controls.Add(lblOrigin);
            Controls.Add(btnCancel);
            Controls.Add(btnSaveFlight);
            Controls.Add(txtConnecting);
            Controls.Add(lblConnecting);
            Controls.Add(nudMaxSeats);
            Controls.Add(lblMaxSeats);
            Controls.Add(dtpTime);
            Controls.Add(lblTime);
            Controls.Add(txtDestination);
            Controls.Add(lblDestination);
            Controls.Add(txtFlightNo);
            Controls.Add(lblFlightNo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAddFlight";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Flight";
            ((System.ComponentModel.ISupportInitialize)nudMaxSeats).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFlightNo;
        private TextBox txtFlightNo;
        private Label lblDestination;
        private TextBox txtDestination;
        private Label lblTime;
        private DateTimePicker dtpTime;
        private Label lblMaxSeats;
        private NumericUpDown nudMaxSeats;
        private Label lblConnecting;
        private TextBox txtConnecting;
        private Button btnSaveFlight;
        private Button btnCancel;
        private Label lblOrigin;
        private TextBox txtOrigin;
    }
}