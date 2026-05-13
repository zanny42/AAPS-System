using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AAPS
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Step 1 — Read what the user typed
            string adminId = txtAdminID.Text;
            string password = txtPassword.Text;

            // Step 2 — Make sure neither box is empty
            if (adminId == "" || password == "")
            {
                lblError.Text = "Please enter your Admin ID and Password.";
                return;
            }

            // Step 3 — Create an Admin object and try to login
            Admin admin = new Admin();

            bool loginSuccess = admin.Login(adminId, password);

            // Step 4 — If login worked, open the main form
            if (loginSuccess == true)
            {
                // Create and show the main form
                FormMain mainForm = new FormMain(admin);
                mainForm.Show();

                // Hide the login form
                this.Hide();
            }
            else
            {
                // Show error message on the form
                lblError.Text = "Wrong Admin ID or Password. Try again.";

                // Clear the password box
                txtPassword.Clear();
            }
        }
    }
}
