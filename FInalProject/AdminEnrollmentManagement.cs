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
    public partial class AdminEnrollmentManagement : Form
    {
        public AdminEnrollmentManagement()
        {
            InitializeComponent();
        }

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

        private void cboStudent_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void LoadStudents()
        {
            cboStudents.DataSource = DataImporter.GetAllStudents();
            cboStudents.DisplayMember = "FullName";
            cboStudents.ValueMember = "UserID";
        }

        private void LoadSections()
        {
            cboSections.DataSource = DataImporter.GetAllCourseSections();
            cboSections.DisplayMember = "SectionDisplay";
            cboSections.ValueMember = "SectionID";

        }

        private void LoadEnrollments()
        {
            dgvEnrollments.DataSource = DataImporter.GetAllEnrollments();
            dgvEnrollments.ClearSelection();
        }


        private void dgvEnrollments_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvEnrollments.Rows[e.RowIndex];

            txtEnrollmentID.Text = row.Cells["EnrollmentID"].Value.ToString();

            cboStudents.SelectedValue = row.Cells["StudentID"].Value;
            cboSections.SelectedValue = row.Cells["SectionID"].Value;
        }


        private void btnAddEnrollment_Click_1(object sender, EventArgs e)
        {
            int studentID = (int)cboStudents.SelectedValue;
            int sectionID = (int)cboSections.SelectedValue;

            string result = DataImporter.AddEnrollment(studentID, sectionID);

            MessageBox.Show(result);

            LoadEnrollments();
        }

        private void btnDeleteProgram_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEnrollmentID.Text))
            {
                MessageBox.Show("Select an enrollment to delete.");
                return;
            }

            int enrollmentID = int.Parse(txtEnrollmentID.Text);

            DataImporter.DeleteEnrollment(enrollmentID);

            LoadEnrollments();
        }

        private void btnSearchEnrollment_Click_1(object sender, EventArgs e)
        {
            string keyword = txtSearchEnrollment.Text.Trim();

            dgvEnrollments.DataSource = DataImporter.SearchEnrollments(keyword);
        }

        private void btnEditEnrollment_Click(object sender, EventArgs e)
        {
            // 1. Make sure EnrollmentID is selected
            if (string.IsNullOrWhiteSpace(txtEnrollmentID.Text))
            {
                MessageBox.Show("Select an enrollment to edit.");
                return;
            }

            // 2. Verify ComboBoxes actually have values
            if (cboStudents.SelectedValue == null)
            {
                MessageBox.Show("No student selected. Check your student dropdown binding.");
                return;
            }

            if (cboSections.SelectedValue == null)
            {
                MessageBox.Show("No section selected. Check your section dropdown binding.");
                return;
            }

            // 3. Convert values
            int enrollmentID;
            int studentID;
            int sectionID;

            if (!int.TryParse(txtEnrollmentID.Text, out enrollmentID))
            {
                MessageBox.Show("Invalid EnrollmentID");
                return;
            }

            if (!int.TryParse(cboStudents.SelectedValue.ToString(), out studentID))
            {
                MessageBox.Show("StudentID not valid");
                return;
            }

            if (!int.TryParse(cboSections.SelectedValue.ToString(), out sectionID))
            {
                MessageBox.Show("SectionID not valid");
                return;
            }

            // 4. Perform update
            DataImporter.UpdateEnrollment(enrollmentID, studentID, sectionID);

            // 5. Refresh grid
            LoadEnrollments();

            MessageBox.Show("Enrollment updated successfully!");
        }

        private void btnRefreshEnrollment_Click(object sender, EventArgs e)
        {
            LoadEnrollments();
        }

        private void AdminEnrollmentManagement_Load(object sender, EventArgs e)
        {
            LoadStudents();
            LoadSections();
            LoadEnrollments();
        }
    }

}
