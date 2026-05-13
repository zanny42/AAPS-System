namespace AAPS
{
    partial class FormAddPassenger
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
            lblName = new Label();
            txtName = new TextBox();
            lblPassport = new Label();
            txtPassport = new TextBox();
            lblFlight = new Label();
            cmbFlight = new ComboBox();
            lblSeat = new Label();
            txtSeat = new TextBox();
            btnSavePassenger = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(30, 30);
            lblName.Name = "lblName";
            lblName.Size = new Size(95, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Passenger Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(30, 52);
            txtName.Name = "txtName";
            txtName.Size = new Size(320, 23);
            txtName.TabIndex = 1;
            // 
            // lblPassport
            // 
            lblPassport.AutoSize = true;
            lblPassport.Location = new Point(30, 90);
            lblPassport.Name = "lblPassport";
            lblPassport.Size = new Size(99, 15);
            lblPassport.TabIndex = 2;
            lblPassport.Text = "Passport Number";
            // 
            // txtPassport
            // 
            txtPassport.Location = new Point(30, 112);
            txtPassport.Name = "txtPassport";
            txtPassport.Size = new Size(320, 23);
            txtPassport.TabIndex = 3;
            // 
            // lblFlight
            // 
            lblFlight.AutoSize = true;
            lblFlight.Location = new Point(30, 150);
            lblFlight.Name = "lblFlight";
            lblFlight.Size = new Size(71, 15);
            lblFlight.TabIndex = 4;
            lblFlight.Text = "Select Flight";
            // 
            // cmbFlight
            // 
            cmbFlight.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFlight.FormattingEnabled = true;
            cmbFlight.Location = new Point(30, 172);
            cmbFlight.Name = "cmbFlight";
            cmbFlight.Size = new Size(320, 23);
            cmbFlight.TabIndex = 5;
            // 
            // lblSeat
            // 
            lblSeat.AutoSize = true;
            lblSeat.Location = new Point(30, 210);
            lblSeat.Name = "lblSeat";
            lblSeat.Size = new Size(76, 15);
            lblSeat.TabIndex = 6;
            lblSeat.Text = "Seat Number";
            // 
            // txtSeat
            // 
            txtSeat.Location = new Point(30, 232);
            txtSeat.Name = "txtSeat";
            txtSeat.Size = new Size(320, 23);
            txtSeat.TabIndex = 7;
            // 
            // btnSavePassenger
            // 
            btnSavePassenger.BackColor = Color.FromArgb(29, 78, 216);
            btnSavePassenger.FlatAppearance.BorderSize = 0;
            btnSavePassenger.FlatStyle = FlatStyle.Flat;
            btnSavePassenger.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSavePassenger.ForeColor = SystemColors.Control;
            btnSavePassenger.Location = new Point(30, 292);
            btnSavePassenger.Name = "btnSavePassenger";
            btnSavePassenger.Size = new Size(150, 38);
            btnSavePassenger.TabIndex = 8;
            btnSavePassenger.Text = "Save Passenger";
            btnSavePassenger.UseVisualStyleBackColor = false;
            btnSavePassenger.Click += btnSavePassenger_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(29, 78, 216);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = SystemColors.Control;
            btnCancel.Location = new Point(200, 292);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 38);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // FormAddPassenger
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 331);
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
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAddPassenger";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Passenger";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblPassport;
        private TextBox txtPassport;
        private Label lblFlight;
        private ComboBox cmbFlight;
        private Label lblSeat;
        private TextBox txtSeat;
        private Button btnSavePassenger;
        private Button btnCancel;
    }
}