namespace AAPS
{
    partial class FormEditFlight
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
            lblOrigin = new Label();
            txtOrigin = new TextBox();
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
            ((System.ComponentModel.ISupportInitialize)nudMaxSeats).BeginInit();
            SuspendLayout();
            // 
            // lblFlightNo
            // 
            lblFlightNo.AutoSize = true;
            lblFlightNo.Location = new Point(30, 30);
            lblFlightNo.Name = "lblFlightNo";
            lblFlightNo.Size = new Size(199, 15);
            lblFlightNo.TabIndex = 1;
            lblFlightNo.Text = "Flight Number (Cannot Be changed)";
            // 
            // txtFlightNo
            // 
            txtFlightNo.BackColor = SystemColors.ButtonFace;
            txtFlightNo.Location = new Point(30, 52);
            txtFlightNo.Name = "txtFlightNo";
            txtFlightNo.ReadOnly = true;
            txtFlightNo.Size = new Size(320, 23);
            txtFlightNo.TabIndex = 2;
            // 
            // lblOrigin
            // 
            lblOrigin.AutoSize = true;
            lblOrigin.Location = new Point(30, 90);
            lblOrigin.Name = "lblOrigin";
            lblOrigin.Size = new Size(62, 15);
            lblOrigin.TabIndex = 13;
            lblOrigin.Text = "Departure ";
            // 
            // txtOrigin
            // 
            txtOrigin.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOrigin.Location = new Point(30, 112);
            txtOrigin.Name = "txtOrigin";
            txtOrigin.Size = new Size(320, 25);
            txtOrigin.TabIndex = 14;
            // 
            // lblDestination
            // 
            lblDestination.AutoSize = true;
            lblDestination.Location = new Point(30, 150);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new Size(67, 15);
            lblDestination.TabIndex = 15;
            lblDestination.Text = "Destination";
            // 
            // txtDestination
            // 
            txtDestination.Location = new Point(30, 172);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(320, 23);
            txtDestination.TabIndex = 16;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(30, 210);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(89, 15);
            lblTime.TabIndex = 17;
            lblTime.Text = "Departure Time";
            // 
            // dtpTime
            // 
            dtpTime.Anchor = AnchorStyles.None;
            dtpTime.CustomFormat = "dd/MM/yyyy HH : mm";
            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.Location = new Point(30, 234);
            dtpTime.Name = "dtpTime";
            dtpTime.RightToLeftLayout = true;
            dtpTime.Size = new Size(320, 23);
            dtpTime.TabIndex = 18;
            // 
            // lblMaxSeats
            // 
            lblMaxSeats.AutoSize = true;
            lblMaxSeats.Location = new Point(30, 270);
            lblMaxSeats.Name = "lblMaxSeats";
            lblMaxSeats.Size = new Size(59, 15);
            lblMaxSeats.TabIndex = 19;
            lblMaxSeats.Text = "Max Seats";
            // 
            // nudMaxSeats
            // 
            nudMaxSeats.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudMaxSeats.Location = new Point(30, 292);
            nudMaxSeats.Maximum = new decimal(new int[] { 853, 0, 0, 0 });
            nudMaxSeats.Minimum = new decimal(new int[] { 200, 0, 0, 0 });
            nudMaxSeats.Name = "nudMaxSeats";
            nudMaxSeats.Size = new Size(320, 25);
            nudMaxSeats.TabIndex = 20;
            nudMaxSeats.Value = new decimal(new int[] { 200, 0, 0, 0 });
            // 
            // lblConnecting
            // 
            lblConnecting.AutoSize = true;
            lblConnecting.Location = new Point(30, 330);
            lblConnecting.Name = "lblConnecting";
            lblConnecting.Size = new Size(107, 15);
            lblConnecting.TabIndex = 21;
            lblConnecting.Text = "Connecting Flights";
            // 
            // txtConnecting
            // 
            txtConnecting.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConnecting.Location = new Point(30, 352);
            txtConnecting.Name = "txtConnecting";
            txtConnecting.Size = new Size(320, 25);
            txtConnecting.TabIndex = 22;
            // 
            // btnSaveFlight
            // 
            btnSaveFlight.BackColor = Color.FromArgb(29, 78, 216);
            btnSaveFlight.Cursor = Cursors.Hand;
            btnSaveFlight.FlatAppearance.BorderSize = 0;
            btnSaveFlight.FlatStyle = FlatStyle.Flat;
            btnSaveFlight.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveFlight.ForeColor = SystemColors.Control;
            btnSaveFlight.Location = new Point(30, 395);
            btnSaveFlight.Name = "btnSaveFlight";
            btnSaveFlight.Size = new Size(150, 38);
            btnSaveFlight.TabIndex = 23;
            btnSaveFlight.Text = "Save Changes";
            btnSaveFlight.UseVisualStyleBackColor = false;
            btnSaveFlight.Click += btnSaveFlight_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(29, 78, 216);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = SystemColors.Control;
            btnCancel.Location = new Point(200, 395);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 38);
            btnCancel.TabIndex = 24;
            btnCancel.Text = "Cancel ";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // FormEditFlight
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 461);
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
            Controls.Add(txtOrigin);
            Controls.Add(lblOrigin);
            Controls.Add(txtFlightNo);
            Controls.Add(lblFlightNo);
            MaximizeBox = false;
            Name = "FormEditFlight";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Flight";
            ((System.ComponentModel.ISupportInitialize)nudMaxSeats).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFlightNo;
        private TextBox txtFlightNo;
        private Label lblOrigin;
        private TextBox txtOrigin;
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
    }
}