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
    public partial class AdminPrerequisitesManagement : Form
    {

        private bool loaded = false;
        public AdminPrerequisitesManagement()
        {
            InitializeComponent();
        }

        private void AdminPrerequisitesManagement_Load(object sender, EventArgs e)
        {
            LoadCourses();
            LoadPrerequisites();
            loaded = true;
        }


        private void LoadCourses()
        {
            DataTable dt = DataImporter.GetCourses();
            cboCourse.DataSource = dt.Copy();
            cboCourse.DisplayMember = "CourseName";
            cboCourse.ValueMember = "CourseID";

            cboRequiredCourse.DataSource = dt;
            cboRequiredCourse.DisplayMember = "CourseName";
            cboRequiredCourse.ValueMember = "CourseID";
        }

        private void LoadPrerequisites()
        {
            dgvPrerequisites.DataSource = DataImporter.GetAllPrerequisites();
            dgvPrerequisites.ClearSelection();

            txtPrerequisiteID.Clear();
            cboCourse.SelectedIndex = -1;
            cboRequiredCourse.SelectedIndex = -1;
        }

        private void dgvPrerequisites_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !loaded) return;

            var row = dgvPrerequisites.Rows[e.RowIndex];

            txtPrerequisiteID.Text = row.Cells["PrerequisiteID"].Value.ToString();
            cboCourse.SelectedValue = Convert.ToInt32(row.Cells["CourseID"].Value);
            cboRequiredCourse.SelectedValue = Convert.ToInt32(row.Cells["RequiredCourseID"].Value);
        }

        private void btnAddPrereq_Click_1(object sender, EventArgs e)
        {
            int courseID = (int)cboCourse.SelectedValue;
            int requiredID = (int)cboRequiredCourse.SelectedValue;

            if (courseID == requiredID)
            {
                MessageBox.Show("A course cannot require itself.");
                return;
            }

            DataImporter.AddPrerequisite(courseID, requiredID);

            LoadPrerequisites();
            MessageBox.Show("Prerequisite added.");
        }

        private void btnEditPrereq_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrerequisiteID.Text))
            {
                MessageBox.Show("Select a prerequisite to edit.");
                return;
            }

            int prereqID = Convert.ToInt32(txtPrerequisiteID.Text);
            int courseID = (int)cboCourse.SelectedValue;
            int requiredID = (int)cboRequiredCourse.SelectedValue;

            if (courseID == requiredID)
            {
                MessageBox.Show("A course cannot require itself.");
                return;
            }

            DataImporter.UpdatePrerequisite(prereqID, courseID, requiredID);

            LoadPrerequisites();
            MessageBox.Show("Prerequisite updated.");
        }

        private void btnDeletePrereq_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrerequisiteID.Text))
            {
                MessageBox.Show("Select a prerequisite to delete.");
                return;
            }

            int id = Convert.ToInt32(txtPrerequisiteID.Text);

            if (MessageBox.Show("Are you sure?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DataImporter.DeletePrerequisite(id);
                LoadPrerequisites();
            }
        }

        private void btnSearchPrereq_Click_1(object sender, EventArgs e)
        {
            string term = txtSearchPrereq.Text.Trim();

            if (string.IsNullOrEmpty(term))
            {
                LoadPrerequisites();
                return;
            }

            dgvPrerequisites.DataSource = DataImporter.SearchPrerequisites(term);
        }

        private void btnRefreshPrereq_Click_1(object sender, EventArgs e)
        {
            LoadPrerequisites();
        }

        // NAVIGATION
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

        private void ReturnToLogin_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationClass.NavigateTo(this, "Form1");
        }
    }
}
