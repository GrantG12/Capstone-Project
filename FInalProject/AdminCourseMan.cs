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
    public partial class AdminCourseMan : Form
    {
        public AdminCourseMan()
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

        private void AdminCourseMan_Load(object sender, EventArgs e)
        {
            LoadCourses();
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.MultiSelect = false;
        }
        private void LoadCourses()
        {
            dgvCourses.DataSource = DataImporter.GetAllCourses();
            dgvCourses.ClearSelection();

        }

        private void btnAddCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseCode.Text) ||
                string.IsNullOrWhiteSpace(txtCourseName.Text) ||
                string.IsNullOrWhiteSpace(txtCredits.Text))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            if (!int.TryParse(txtCredits.Text, out int credits))
            {
                MessageBox.Show("Credits must be a number.");
                return;
            }

            int newID = DataImporter.AddCourse(txtCourseCode.Text, txtCourseName.Text, credits);

            txtCourseID.Text = newID.ToString();   // NEW → Display CourseID

            LoadCourses();
            MessageBox.Show("Course added!");
        }


        private void btnEditCourse_Click(object sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a course to edit.");
                return;
            }

            int courseID = Convert.ToInt32(dgvCourses.SelectedRows[0].Cells["CourseID"].Value);

            if (!int.TryParse(txtCredits.Text, out int credits))
            {
                MessageBox.Show("Credits must be a number.");
                return;
            }

            DataImporter.UpdateCourse(courseID, txtCourseCode.Text, txtCourseName.Text, credits);

            txtCourseID.Text = courseID.ToString();  // NEW

            LoadCourses();
            MessageBox.Show("Course updated!");
        }


        private void btnDeleteCourse_Click(object sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a course to delete.");
                return;
            }

            int courseID = Convert.ToInt32(dgvCourses.SelectedRows[0].Cells["CourseID"].Value);

            if (MessageBox.Show("Are you sure?", "Confirm Delete",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DataImporter.DeleteCourse(courseID);
                LoadCourses();
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCourses();
        }

        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCourses.Rows[e.RowIndex];

                txtCourseID.Text = row.Cells["CourseID"].Value.ToString();
                txtCourseCode.Text = row.Cells["CourseCode"].Value.ToString();
                txtCourseName.Text = row.Cells["CourseName"].Value.ToString();
                txtCredits.Text = row.Cells["Credits"].Value.ToString();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string term = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(term))
            {
                MessageBox.Show("Enter a keyword to search.");
                return;
            }

            dgvCourses.DataSource = DataImporter.SearchCourses(term);
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadCourses();
        }
    }
}
