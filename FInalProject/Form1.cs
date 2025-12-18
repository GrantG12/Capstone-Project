using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FInalProject
{
    public partial class Form1 : Form
    {
        private const string CsvFileName = "Schedule and Catalog - Dashboard - SSS (USERS).csv";

        public static int LoggedInUserID { get; private set; }

        public Form1()
        {
            InitializeComponent();
        }
        public void Form1_Load(object sender, EventArgs e)
        {
            
        }
        private void LoginBt_Click(object sender, EventArgs e)
        {
            string email = UserNameTb.Text.Trim();
            string password = PassWordTb.Text;

            // HARD-CODED ADMIN LOGIN
            if (email == "admin" && password == "password")
            {
                AdminLogin nextForm = new AdminLogin();
                nextForm.Show();
                this.Hide();
                return;
            }

            // 1. AUTHENTICATE USER
            var result = DataImporter.AuthenticateUser(email, password);

            if (!result.IsAuthenticated)
            {
                MessageBox.Show("Invalid username or password.");
                return;
            }

            string storedRole = result.StoredRole;
            DateTime storedBirthday = result.StoredBirthday;
            string storedPasswordHash = result.StoredPasswordHash;

            // 2. GET USERID FROM EMAIL  
            int userID = DataImporter.GetUserIDByEmail(email);

            if (userID <= 0)
            {
                MessageBox.Show("User account error: ID not found.", "Error");
                return;
            }

            // Store globally for instructor + student pages
            Form1.LoggedInUserID = userID;

            // 3. ACCOUNT SETUP CHECK  
            bool isDefaultPassword = PasswordHasher.VerifyPassword("0", storedPasswordHash);
            bool needsSetup = isDefaultPassword || (storedBirthday == DataImporter.DEFAULT_BIRTHDAY);

            if (needsSetup)
            {
                MessageBox.Show("Account setup is required. Please set your password and birthday.", "Action Required");

                NewInstructorPassword setupForm = new NewInstructorPassword(email);
                setupForm.Show();
                this.Hide();
                return;
            }

            // 4. ROLE ROUTING  
            if (storedRole == "PRO")   // Instructor
            {
                InstructorLogin nextForm = new InstructorLogin(userID);  // pass userID
                nextForm.Show();
                this.Hide();
                return;
            }
            else if (storedRole == "STD")  // Student
            {
                StudentLogin nextForm = new StudentLogin(userID);  // userID already saved globally
                nextForm.Show();
                this.Hide();
                return;
            }
            else if (storedRole == "ADM")
            {
                AdminLogin nextForm = new AdminLogin();
                nextForm.Show();
                this.Hide();
                return;
            }
            else
            {
                MessageBox.Show($"Unknown user role: {storedRole}", "Error");
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            // Empty event handler, keeping for completeness if it's referenced in the designer file.
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string hashOfZero = PasswordHasher.HashPassword("0");
            MessageBox.Show(hashOfZero, "Copy this hash!");
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            try
            {
                // Run the full chain of table population
                DataImporter.PopulateAllTables();

                MessageBox.Show(
                    "All tables populated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show(
                    "A SQL error occurred while populating tables:\n\n" + sqlEx.Message,
                    "SQL Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Population failed:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}