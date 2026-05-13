namespace AAPS
{
    partial class FormLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            panelCard = new Panel();
            lblError = new Label();
            btnLogin = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtAdminID = new TextBox();
            lblAdminID = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();

            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();

            SuspendLayout();

            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 42, 58);
            ClientSize = new Size(800, 500);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AAPS Login";

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(180, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(425, 32);
            lblTitle.Text = "Automatic Airline Passenger System";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(180, 190, 200);
            lblSubtitle.Location = new Point(340, 85);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(137, 19);
            lblSubtitle.Text = "Admin Login Portal";

            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Location = new Point(438, 132);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(320, 280);

            // 
            // lblAdminID
            // 
            lblAdminID.AutoSize = true;
            lblAdminID.ForeColor = Color.FromArgb(64, 64, 64);
            lblAdminID.Location = new Point(30, 30);
            lblAdminID.Name = "lblAdminID";
            lblAdminID.Size = new Size(57, 15);
            lblAdminID.Text = "Admin ID";

            // 
            // txtAdminID
            // 
            txtAdminID.Font = new Font("Segoe UI", 10F);
            txtAdminID.Location = new Point(30, 52);
            txtAdminID.Name = "txtAdminID";
            txtAdminID.Size = new Size(260, 25);

            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.ForeColor = Color.FromArgb(64, 64, 64);
            lblPassword.Location = new Point(30, 100);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.Text = "Password";

            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(30, 122);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(260, 25);

            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(29, 78, 216);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(30, 175);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(260, 40);
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;

            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(30, 225);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 15);

            // 
            // pictureBox1
            // 
            pictureBox1.ImageLocation = @"C:\Users\zubai\Downloads\loginpic.png";
            pictureBox1.Location = new Point(29, 132);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(370, 280);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabStop = false;

            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(1, 447);
            label1.Name = "label1";
            label1.Size = new Size(799, 44);
            label1.Text = "AAPS | The Future of Airline Automation";
            label1.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // Add controls to panel
            // 
            panelCard.Controls.Add(lblAdminID);
            panelCard.Controls.Add(txtAdminID);
            panelCard.Controls.Add(lblPassword);
            panelCard.Controls.Add(txtPassword);
            panelCard.Controls.Add(btnLogin);
            panelCard.Controls.Add(lblError);

            // 
            // Add controls to form
            // 
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(panelCard);
            Controls.Add(pictureBox1);
            Controls.Add(label1);

            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Panel panelCard;
        private Label lblAdminID;
        private TextBox txtAdminID;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;
        private Label label1;
        private PictureBox pictureBox1;
    }
}