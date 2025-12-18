using System;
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
    public partial class StudentEnrollmentForm : Form
    {
        private int _studentID;
        public StudentEnrollmentForm(int studentID)
        {
            InitializeComponent();
            _studentID = studentID;
        }

        private void StudentEnrollmentForm_Load(object sender, EventArgs e)
        {
            cboSections.DataSource = DataImporter.GetAllCourseSections();
            cboSections.DisplayMember = "SectionDisplay";
            cboSections.ValueMember = "SectionID";

            LoadMyEnrollments();
        }

        private void LoadMyEnrollments()
        {
            dgvMyEnrollments.DataSource = DataImporter.ExecuteDataTable(@"
        SELECT 
            e.EnrollmentID,
            c.CourseCode,
            cs.SectionNumber,
            cs.MoodleName
        FROM Enrollment e
        JOIN CourseSection cs ON e.SectionID = cs.SectionID
        JOIN Course c ON cs.CourseID = c.CourseID
        WHERE e.StudentID = @sid",
                new SqlParameter("@sid", _studentID));
        }

        private void btnAddEnrollment_Click(object sender, EventArgs e)
        {
       
            int sectionID = Convert.ToInt32(cboSections.SelectedValue);
            string result = DataImporter.AddEnrollment(_studentID, sectionID);
            MessageBox.Show(result);
            LoadMyEnrollments();
        }

        private void button1_Click(object sender, EventArgs e)
        {
 
            if (dgvMyEnrollments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a course to drop.");
                return;
            }

            int enrollmentID = Convert.ToInt32(
                dgvMyEnrollments.SelectedRows[0].Cells["EnrollmentID"].Value);

            DataImporter.DeleteEnrollment(enrollmentID);

            MessageBox.Show("Course dropped.");
            LoadMyEnrollments();
        }

        private void InstructorHomebtn_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "StudentLogin", Form1.LoggedInUserID);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dgvMyEnrollments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ReturnToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationClass.NavigateTo(this, "Form1");
        }
    }
}
