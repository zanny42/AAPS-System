namespace AAPS
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panelSidebar = new Panel();
            btnLogout = new Button();
            btnCheckIn = new Button();
            btnPassengers = new Button();
            btnFlights = new Button();
            btnDashboard = new Button();
            lblDivider = new Label();
            lblAdminName = new Label();
            lblAppTitle = new Label();
            panelTopBar = new Panel();
            lblPageTitle = new Label();
            panelContent = new Panel();
            pictureBox1 = new PictureBox();
            panelSidebar.SuspendLayout();
            panelTopBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(30, 42, 58);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Controls.Add(btnCheckIn);
            panelSidebar.Controls.Add(btnPassengers);
            panelSidebar.Controls.Add(btnFlights);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Controls.Add(lblDivider);
            panelSidebar.Controls.Add(lblAdminName);
            panelSidebar.Controls.Add(lblAppTitle);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(200, 600);
            panelSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(30, 42, 58);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F);
            btnLogout.ForeColor = Color.FromArgb(255, 100, 100);
            btnLogout.Location = new Point(0, 510);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(20, 0, 0, 0);
            btnLogout.Size = new Size(200, 45);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = Color.FromArgb(30, 42, 58);
            btnCheckIn.Cursor = Cursors.Hand;
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Font = new Font("Segoe UI", 10F);
            btnCheckIn.ForeColor = Color.White;
            btnCheckIn.Location = new Point(0, 235);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Padding = new Padding(20, 0, 0, 0);
            btnCheckIn.Size = new Size(200, 45);
            btnCheckIn.TabIndex = 6;
            btnCheckIn.Text = "Check-In";
            btnCheckIn.TextAlign = ContentAlignment.MiddleLeft;
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // btnPassengers
            // 
            btnPassengers.BackColor = Color.FromArgb(30, 42, 58);
            btnPassengers.Cursor = Cursors.Hand;
            btnPassengers.FlatAppearance.BorderSize = 0;
            btnPassengers.FlatStyle = FlatStyle.Flat;
            btnPassengers.Font = new Font("Segoe UI", 10F);
            btnPassengers.ForeColor = Color.White;
            btnPassengers.Location = new Point(0, 190);
            btnPassengers.Name = "btnPassengers";
            btnPassengers.Padding = new Padding(20, 0, 0, 0);
            btnPassengers.Size = new Size(200, 45);
            btnPassengers.TabIndex = 5;
            btnPassengers.Text = "Passengers";
            btnPassengers.TextAlign = ContentAlignment.MiddleLeft;
            btnPassengers.UseVisualStyleBackColor = false;
            btnPassengers.Click += btnPassengers_Click;
            // 
            // btnFlights
            // 
            btnFlights.BackColor = Color.FromArgb(30, 42, 58);
            btnFlights.Cursor = Cursors.Hand;
            btnFlights.FlatAppearance.BorderSize = 0;
            btnFlights.FlatStyle = FlatStyle.Flat;
            btnFlights.Font = new Font("Segoe UI", 10F);
            btnFlights.ForeColor = Color.White;
            btnFlights.Location = new Point(0, 145);
            btnFlights.Name = "btnFlights";
            btnFlights.Padding = new Padding(20, 0, 0, 0);
            btnFlights.Size = new Size(200, 45);
            btnFlights.TabIndex = 4;
            btnFlights.Text = "Flights";
            btnFlights.TextAlign = ContentAlignment.MiddleLeft;
            btnFlights.UseVisualStyleBackColor = false;
            btnFlights.Click += btnFlights_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(50, 65, 82);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(0, 100);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(20, 0, 0, 0);
            btnDashboard.Size = new Size(200, 45);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // lblDivider
            // 
            lblDivider.BackColor = Color.FromArgb(50, 65, 82);
            lblDivider.Location = new Point(0, 85);
            lblDivider.Name = "lblDivider";
            lblDivider.Size = new Size(200, 1);
            lblDivider.TabIndex = 2;
            // 
            // lblAdminName
            // 
            lblAdminName.AutoSize = true;
            lblAdminName.ForeColor = Color.FromArgb(128, 149, 170);
            lblAdminName.Location = new Point(20, 55);
            lblAdminName.Name = "lblAdminName";
            lblAdminName.Size = new Size(99, 15);
            lblAdminName.TabIndex = 1;
            lblAdminName.Text = "Welcome, Admin";
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(20, 20);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(68, 30);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "AAPS";
            // 
            // panelTopBar
            // 
            panelTopBar.BackColor = Color.White;
            panelTopBar.Controls.Add(lblPageTitle);
            panelTopBar.Location = new Point(200, 0);
            panelTopBar.Name = "panelTopBar";
            panelTopBar.Size = new Size(794, 55);
            panelTopBar.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(30, 42, 58);
            lblPageTitle.Location = new Point(20, 15);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(97, 23);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Dashboard";
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(240, 242, 245);
            panelContent.Location = new Point(200, 55);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(791, 341);
            panelContent.TabIndex = 2;
            // 
            // pictureBox1
            // 
            // pictureBox1
            // 
            pictureBox1.ImageLocation = @"C:\Users\zubai\Downloads\main form.png";
            pictureBox1.Location = new Point(200, 402);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(791, 198);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(990, 600);
            Controls.Add(pictureBox1);
            Controls.Add(panelContent);
            Controls.Add(panelTopBar);
            Controls.Add(panelSidebar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AAPS";
            Load += FormMain_Load;
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelTopBar.ResumeLayout(false);
            panelTopBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Label lblAppTitle;
        private Label lblAdminName;
        private Label lblDivider;
        private Button btnDashboard;
        private Button btnFlights;
        private Button btnPassengers;
        private Button btnCheckIn;
        private Button btnLogout;
        private Panel panelTopBar;
        private Label lblPageTitle;
        private Panel panelContent;
        private PictureBox pictureBox1;
    }
}