using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FInalProject
{
    public partial class AUCNlb : Form
    {
        private int selectedUserID = -1;
        private DataTable allUsersTable;

        public AUCNlb()
        {
            InitializeComponent();
        }

        private void AUCNlb_Load(object sender, EventArgs e)
        {
            // Setup DataGridView
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            RefreshUserList();
        }

        private void RefreshUserList()
        {
            allUsersTable = DataImporter.GetAllUsers();
            dataGridView1.DataSource = allUsersTable;

            // Hide UserID column if you don't want it visible
            if (dataGridView1.Columns["UserID"] != null)
            {
                dataGridView1.Columns["UserID"].Visible = false;
            }

            ClearForm();
        }

        private void ClearForm()
        {
            selectedUserID = -1;

            // Clear all input textboxes if they exist
            if (AUFNtb != null) AUFNtb.Clear();
            if (AULNtb != null) AULNtb.Clear();
            if (AUMNtb != null) AUMNtb.Clear();
            if (AUPtb != null) AUPtb.Clear();
            if (AUDatetb != null) AUDatetb.Value = DateTime.Now;
            if (comboBox1 != null) comboBox1.SelectedIndex = 0;
        }

        // REAL-TIME SEARCH - Add this event to your search textbox
        private void searchFirstNameTb_TextChanged(object sender, EventArgs e)
        {
            FilterByFirstName(AUSearchtb.Text.Trim());
        }

        private void FilterByFirstName(string firstName)
        {
            if (allUsersTable == null) return;

            if (string.IsNullOrWhiteSpace(firstName))
            {
                // Show all if search is empty
                dataGridView1.DataSource = allUsersTable;
                return;
            }

            // Escape single quotes to prevent errors
            string escapedSearch = firstName.Replace("'", "''");

            // Create a filtered view
            DataView filteredView = new DataView(allUsersTable);
            filteredView.RowFilter = $"FirstName LIKE '%{escapedSearch}%'";

            dataGridView1.DataSource = filteredView;
        }      

        private void UserSearchbt_Click(object sender, EventArgs e)
        {
            // If you want a button to trigger search instead of real-time
            // You can use this instead
            if (AUSearchtb != null)
            {
                FilterByFirstName(AUSearchtb.Text.Trim());
            }
        }

        private void UserAddbt_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (AULNtb == null || AUPtb == null || string.IsNullOrWhiteSpace(AULNtb.Text) || string.IsNullOrWhiteSpace(AUPtb.Text))
            {
                MessageBox.Show("Lastname and Password are required!", "Validation Error");
                return;
            }

            if (AULNtb == null || AUDatetb == null || string.IsNullOrWhiteSpace(AUFNtb.Text) || string.IsNullOrWhiteSpace(AUDatetb.Text))
            {
                MessageBox.Show("First Name and Birthday are required!", "Validation Error");
                return;
            }

            string plainPassword = AUPtb.Text;

            string middleName = AUMNtb?.Text.Trim() ?? "";
            string middleInitial = "";
            if (!string.IsNullOrWhiteSpace(middleName))
            {
                middleInitial = middleName.Substring(0, 1).ToUpper();
            }

            // AUTO-GENERATE EMAIL ADDRESS
            // Format: LastName + FirstInitial + MiddleInitial (if exists) + @tiffin.edu
            string lastName = AULNtb.Text.Trim();
            string firstInitial = AUFNtb.Text.Trim().Substring(0, 1).ToUpper();
            string generatedEmail = lastName.ToLower() + firstInitial.ToLower();

            if (!string.IsNullOrWhiteSpace(middleInitial))
            {
                generatedEmail += middleInitial.ToLower();
            }

            generatedEmail += "@tiffin.edu";


            bool success = DataImporter.CreateUser(
                lastName,
                AUFNtb.Text.Trim(),
                middleInitial, // Automatically extracted
                middleName,
                AUDatetb?.Value ?? DateTime.Now,
                generatedEmail, // Auto-generated email
                plainPassword,
                comboBox1?.SelectedItem?.ToString() ?? "STD"
   );

            if (success)
            {
                MessageBox.Show($"User created successfully!\n\nEmail: {generatedEmail}\nPassword: {plainPassword}\n\n(Save this information - password cannot be retrieved later)",
                               "Success",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
                RefreshUserList();
            }
        }

        private void UserEditbt_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1)
            {
                MessageBox.Show("Please select a user from the grid to update!", "Error");
                return;
            }

            if (AUFNtb == null || AULNtb == null || string.IsNullOrWhiteSpace(AUFNtb.Text) || string.IsNullOrWhiteSpace(AULNtb.Text))
            {
                MessageBox.Show("First Name and Last Name are required!", "Validation Error");
                return;
            }

            // AUTO-EXTRACT MIDDLE INITIAL FROM MIDDLE NAME
            string middleName = AUMNtb?.Text.Trim() ?? "";
            string middleInitial = "";
            if (!string.IsNullOrWhiteSpace(middleName))
            {
                middleInitial = middleName.Substring(0, 1).ToUpper();
            }

            // AUTO-GENERATE EMAIL ADDRESS
            string lastName = AULNtb.Text.Trim();
            string firstInitial = AUFNtb.Text.Trim().Substring(0, 1).ToUpper();
            string generatedEmail = lastName.ToLower() + firstInitial.ToLower();

            if (!string.IsNullOrWhiteSpace(middleInitial))
            {
                generatedEmail += middleInitial.ToLower();
            }

            generatedEmail += "@tiffin.edu";

            // Update the email textbox to show the generated email
            if (AUElb != null)
            {
                AUElb.Text = generatedEmail;
            }

            bool success = DataImporter.UpdateUser(
                selectedUserID,
                lastName,
                AUFNtb.Text.Trim(),
                middleInitial, // Automatically extracted
                middleName,
                AUDatetb?.Value ?? DateTime.Now,
                generatedEmail, // Auto-generated email
                comboBox1?.SelectedItem?.ToString() ?? "STD"
            );

            if (success)
            {
                MessageBox.Show("User updated successfully!", "Success");
                RefreshUserList();
            }
        }
       

        private void UserDeletebt_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1)
            {
                MessageBox.Show("Please select a user from the grid to delete!", "Error");
                return;
            }

            string firstName = AUFNtb?.Text ?? "this user";
            string lastName = AULNtb?.Text ?? "";

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete {firstName} {lastName}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                bool success = DataImporter.DeleteUser(selectedUserID);

                if (success)
                {
                    MessageBox.Show("User deleted successfully!", "Success");
                    RefreshUserList();
                }
            }
        }

        // Optional: Reset Password Button
        private void ResetPasswordbt_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1)
            {
                MessageBox.Show("Please select a user from the grid!", "Error");
                return;
            }

            if (AUPtb == null || string.IsNullOrWhiteSpace(AUPtb.Text))
            {
                MessageBox.Show("Please enter a new password!", "Error");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Reset password for {AUFNtb?.Text} {AULNtb?.Text}?",
                "Confirm Password Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                string plainPassword = AUPtb.Text;
                string lastName = AULNtb.Text.Trim();
                string firstInitial = AUFNtb.Text.Trim().Substring(0, 1).ToUpper();
                string generatedEmail = lastName.ToLower() + firstInitial.ToLower();
                bool success = DataImporter.ResetUserPassword(generatedEmail, plainPassword);

                if (success)
                {
                    MessageBox.Show($"Password reset successfully!\n\nNew Password: {plainPassword}\n\n(Save this password - it cannot be retrieved later)",
                                   "Success",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Information);
                    AUPtb.Clear();
                }
            }
        }

        // Navigation buttons (your existing code)
        private void AdminHomeBt_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "AdminLogin");
        }

        private void UserMan_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "AdminUserMan");
        }

        private void CourseMag_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "CourseManagement");
        }

        private void EnrollmentMan_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "EnrollmentManagement");
        }

        private void ReturnToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationClass.NavigateTo(this, "Form1");
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void AUDatetb_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                try
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    // Use column INDEX instead of name
                    // UserID is typically the first column (index 0)
                    selectedUserID = Convert.ToInt32(row.Cells[0].Value);

                    MessageBox.Show($"Selected UserID: {selectedUserID}", "Debug"); // TEMPORARY

                    // Populate fields using column indexes
                    // Adjust these numbers based on your actual column order
                    if (AUFNtb != null && row.Cells[2].Value != null) // FirstName
                        AUFNtb.Text = row.Cells[2].Value.ToString();

                    if (AULNtb != null && row.Cells[1].Value != null) // LastName
                        AULNtb.Text = row.Cells[1].Value.ToString();

                    if (AUMNtb != null && row.Cells[4].Value != null) // MiddleName
                        AUMNtb.Text = row.Cells[4].Value.ToString();

                    if (AUDatetb != null && row.Cells[5].Value != null) // Birthday
                        AUDatetb.Value = Convert.ToDateTime(row.Cells[5].Value);

                    if (comboBox1 != null && row.Cells[7].Value != null) // URole
                    {
                        string roleValue = row.Cells[7].Value.ToString();
                        if (comboBox1.Items.Contains(roleValue))
                        {
                            comboBox1.SelectedItem = roleValue;
                        }
                    }

                    if (AUPtb != null)
                        AUPtb.Clear(); // Don't show password
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error selecting user: {ex.Message}", "Selection Error");
                }
            }
        }
    }
}