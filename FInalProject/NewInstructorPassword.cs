using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FInalProject
{
    public partial class NewInstructorPassword : Form
    {
        private readonly string _email;    // The email passed from login

        public NewInstructorPassword(string email)
        {
            InitializeComponent();
            _email = email;

            PassWordTb.PasswordChar = '*';
            ConfirmPassWordTb.PasswordChar = '*';

            dtpBirthdayPicker.MaxDate = DateTime.Today;
        }

        private void LoginBt_Click(object sender, EventArgs e)
        {
            string newPass = PassWordTb.Text.Trim();
            string confirmPass = ConfirmPassWordTb.Text.Trim();
            DateTime birthday = dtpBirthdayPicker.Value.Date;

            // ---------------- VALIDATION -----------------

            if (string.IsNullOrWhiteSpace(newPass) || string.IsNullOrWhiteSpace(confirmPass))
            {
                MessageBox.Show("Password fields cannot be empty.");
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            if (newPass.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.");
                return;
            }

            if (birthday == DataImporter.DEFAULT_BIRTHDAY)
            {
                MessageBox.Show("Please select your real birth date.");
                return;
            }

            // ---------------- UPDATE DATABASE -----------------

            bool success = DataImporter.CompleteUserSetup(_email, newPass, birthday);

            if (!success)
            {
                MessageBox.Show("Setup failed. Contact support.");
                return;
            }

            // ---------------- REDIRECT AFTER SETUP -----------------

            int userID = DataImporter.GetUserIDByEmail(_email);
            string role = DataImporter.GetUserRoleByEmail(_email);

            MessageBox.Show("Account setup complete!");

            if (role == "PRO")
            {
                InstructorLogin form = new InstructorLogin(userID);
                form.Show();
            }
            else if (role == "STD")
            {
                StudentLogin form = new StudentLogin(userID);
                form.Show();
            }
            else if (role == "ADM")
            {
                AdminLogin form = new AdminLogin();
                form.Show();
            }

            this.Close();
        }
    }
}
