namespace AAPS
{
    partial class FormEditPassenger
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
            lblID = new Label();
            txtID = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblPassport = new Label();
            btnCancel = new Button();
            btnSavePassenger = new Button();
            txtSeat = new TextBox();
            lblSeat = new Label();
            cmbFlight = new ComboBox();
            lblFlight = new Label();
            txtPassport = new TextBox();
            SuspendLayout();
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(30, 30);
            lblID.Name = "lblID";
            lblID.Size = new Size(189, 15);
            lblID.TabIndex = 0;
            lblID.Text = "Passenger ID (Cannot be changed)";
            lblID.Click += lblID_Click;
            // 
            // txtID
            // 
            txtID.BackColor = SystemColors.ButtonFace;
            txtID.Location = new Point(30, 64);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(320, 23);
            txtID.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(30, 90);
            lblName.Name = "lblName";
            lblName.Size = new Size(95, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Passenger Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(30, 112);
            txtName.Name = "txtName";
            txtName.Size = new Size(320, 23);
            txtName.TabIndex = 3;
            // 
            // lblPassport
            // 
            lblPassport.AutoSize = true;
            lblPassport.Location = new Point(30, 148);
            lblPassport.Name = "lblPassport";
            lblPassport.Size = new Size(99, 15);
            lblPassport.TabIndex = 4;
            lblPassport.Text = "Passport Number";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(29, 78, 216);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = SystemColors.Control;
            btnCancel.Location = new Point(200, 350);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 38);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSavePassenger
            // 
            btnSavePassenger.BackColor = Color.FromArgb(29, 78, 216);
            btnSavePassenger.FlatAppearance.BorderSize = 0;
            btnSavePassenger.FlatStyle = FlatStyle.Flat;
            btnSavePassenger.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSavePassenger.ForeColor = SystemColors.Control;
            btnSavePassenger.Location = new Point(30, 350);
            btnSavePassenger.Name = "btnSavePassenger";
            btnSavePassenger.Size = new Size(150, 38);
            btnSavePassenger.TabIndex = 15;
            btnSavePassenger.Text = "Save Passenger";
            btnSavePassenger.UseVisualStyleBackColor = false;
            btnSavePassenger.Click += btnSavePassenger_Click_1;
            // 
            // txtSeat
            // 
            txtSeat.Location = new Point(30, 290);
            txtSeat.Name = "txtSeat";
            txtSeat.Size = new Size(320, 23);
            txtSeat.TabIndex = 14;
            // 
            // lblSeat
            // 
            lblSeat.AutoSize = true;
            lblSeat.Location = new Point(30, 268);
            lblSeat.Name = "lblSeat";
            lblSeat.Size = new Size(76, 15);
            lblSeat.TabIndex = 13;
            lblSeat.Text = "Seat Number";
            // 
            // cmbFlight
            // 
            cmbFlight.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFlight.FormattingEnabled = true;
            cmbFlight.Location = new Point(30, 230);
            cmbFlight.Name = "cmbFlight";
            cmbFlight.Size = new Size(320, 23);
            cmbFlight.TabIndex = 12;
            // 
            // lblFlight
            // 
            lblFlight.AutoSize = true;
            lblFlight.Location = new Point(30, 208);
            lblFlight.Name = "lblFlight";
            lblFlight.Size = new Size(71, 15);
            lblFlight.TabIndex = 11;
            lblFlight.Text = "Select Flight";
            // 
            // txtPassport
            // 
            txtPassport.Location = new Point(30, 170);
            txtPassport.Name = "txtPassport";
            txtPassport.Size = new Size(320, 23);
            txtPassport.TabIndex = 10;
            // 
            // FormEditPassenger
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 411);
            Controls.Add(btnCancel);
            Controls.Add(btnSavePassenger);
            Controls.Add(txtSeat);
            Controls.Add(lblSeat);
            Controls.Add(cmbFlight);
            Controls.Add(lblFlight);
            Controls.Add(txtPassport);
            Controls.Add(lblPassport);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtID);
            Controls.Add(lblID);
            Name = "FormEditPassenger";
            Text = "FormEditPassenger";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblID;
        private TextBox txtID;
        private Label lblName;
        private TextBox txtName;
        private Label lblPassport;
        private Button btnCancel;
        private Button btnSavePassenger;
        private TextBox txtSeat;
        private Label lblSeat;
        private ComboBox cmbFlight;
        private Label lblFlight;
        private TextBox txtPassport;

        // Added event handler to resolve CS0103: lblID_Click not found.
        private void lblID_Click(object sender, System.EventArgs e)
        {
            // Intentionally empty: clicking the label is not required to perform any action.
        }
    }
}