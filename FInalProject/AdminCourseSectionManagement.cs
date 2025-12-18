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
    public partial class AdminCourseSectionManagement : Form
    {
        public AdminCourseSectionManagement()
        {
            InitializeComponent();
        }

       private void AdminCourseSectionManagement_Load(object sender, EventArgs e)
        {
 
            try
            {
                LoadLookups();
                LoadSections();

                dgvSections.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvSections.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading section management: " + ex.Message);
            }
        }

        // ------------- HELPER METHODS ----------------

        private void LoadLookups()
        {
            // Courses
            cmbCourse.DataSource = DataImporter.GetCourses();
            cmbCourse.DisplayMember = "CourseName";
            cmbCourse.ValueMember = "CourseID";

            // Instructors (PRO role)
            cmbInstructor.DataSource = DataImporter.GetInstructors();
            cmbInstructor.DisplayMember = "FullName";
            cmbInstructor.ValueMember = "UserID";

            // Years
            cmbYear.DataSource = DataImporter.GetYears();
            cmbYear.DisplayMember = "AcademicYear";
            cmbYear.ValueMember = "AcademicYearID";

            // Terms
            cmbTerm.DataSource = DataImporter.GetTerms();
            cmbTerm.DisplayMember = "TermName";
            cmbTerm.ValueMember = "AcademicTermID";

            // Sessions
            cmbSession.DataSource = DataImporter.GetSessions();
            cmbSession.DisplayMember = "SessionName";
            cmbSession.ValueMember = "AcademicSessionID";

            // Classrooms
            cmbClassroom.DataSource = DataImporter.GetClassrooms();
            cmbClassroom.DisplayMember = "RoomLabel";
            cmbClassroom.ValueMember = "ClassroomID";
            cmbClassroom.SelectedIndex = -1; // allow null
        }

        private void LoadSections()
        {
            dgvSections.DataSource = DataImporter.GetAllSections();
            dgvSections.ClearSelection();
            ClearForm();
        }

        private void ClearForm()
        {
            txtSectionID.Text = "";
            txtSectionNumber.Text = "";
            txtDay.Text = "";
            txtStartTime.Text = "";
            txtEndTime.Text = "";
            txtOpenSeats.Text = "";
            txtMaxSeats.Text = "";
            txtAdds.Text = "";
            txtDrops.Text = "";
            txtWaitList.Text = "";
            txtMoodleName.Text = "";
            txtMaterialFee.Text = "";
            txtMaterialFeeAmount.Text = "";
            txtBookFee.Text = "";
            txtBookFeeAmount.Text = "";

            cmbCourse.SelectedIndex = -1;
            cmbInstructor.SelectedIndex = -1;
            cmbYear.SelectedIndex = -1;
            cmbTerm.SelectedIndex = -1;
            cmbSession.SelectedIndex = -1;
            cmbClassroom.SelectedIndex = -1;
        }

        private int ParseIntFromTextBox(TextBox tb, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
                return 0;

            if (!int.TryParse(tb.Text.Trim(), out int result))
            {
                throw new Exception($"{fieldName} must be a whole number.");
            }
            return result;
        }

        private decimal? ParseNullableDecimal(TextBox tb)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
                return null;

            if (!decimal.TryParse(tb.Text.Trim(), out decimal result))
                throw new Exception($"Invalid number: {tb.Text}");

            return result;
        }

        // ------------- GRID SELECTION ----------------

        private void dgvSections_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSections.Rows[e.RowIndex];

            txtSectionID.Text = row.Cells["SectionID"].Value.ToString();
            txtSectionNumber.Text = row.Cells["SectionNumber"].Value?.ToString();
            txtDay.Text = row.Cells["Day"].Value?.ToString();

            txtStartTime.Text = row.Cells["StartTime"].Value?.ToString();
            txtEndTime.Text = row.Cells["EndTime"].Value?.ToString();

            txtOpenSeats.Text = row.Cells["OpenSeats"].Value?.ToString();
            txtMaxSeats.Text = row.Cells["MaxSeats"].Value?.ToString();
            txtAdds.Text = row.Cells["Adds"].Value?.ToString();
            txtDrops.Text = row.Cells["Drops"].Value?.ToString();
            txtWaitList.Text = row.Cells["WaitList"].Value?.ToString();
            txtMoodleName.Text = row.Cells["MoodleName"].Value?.ToString();

            txtMaterialFee.Text = row.Cells["MaterialFee"].Value?.ToString();
            txtMaterialFeeAmount.Text = row.Cells["MaterialFeeAmount"].Value?.ToString();
            txtBookFee.Text = row.Cells["BookFee"].Value?.ToString();
            txtBookFeeAmount.Text = row.Cells["BookFeeAmount"].Value?.ToString();

            // Set combo values
            cmbCourse.SelectedValue = row.Cells["CourseID"].Value;
            cmbInstructor.SelectedValue = row.Cells["InstructorID"].Value;
            cmbYear.SelectedValue = row.Cells["AcademicYearID"].Value;
            cmbTerm.SelectedValue = row.Cells["AcademicTermID"].Value;
            cmbSession.SelectedValue = row.Cells["AcademicSessionID"].Value;

            if (row.Cells["ClassroomID"].Value == DBNull.Value)
                cmbClassroom.SelectedIndex = -1;
            else
                cmbClassroom.SelectedValue = row.Cells["ClassroomID"].Value;
        }

        // ------------- ADD SECTION ----------------

        private void btnAddSection_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (cmbCourse.SelectedValue == null ||
                    cmbInstructor.SelectedValue == null ||
                    cmbYear.SelectedValue == null ||
                    cmbTerm.SelectedValue == null ||
                    cmbSession.SelectedValue == null)
                {
                    MessageBox.Show("Course, Instructor, Year, Term, and Session are required.");
                    return;
                }

                if (!TimeSpan.TryParse(txtStartTime.Text.Trim(), out TimeSpan startTime) ||
                    !TimeSpan.TryParse(txtEndTime.Text.Trim(), out TimeSpan endTime))
                {
                    MessageBox.Show("Invalid time format. Use HH:mm (e.g., 09:30, 14:00).");
                    return;
                }

                int? classroomID = null;
                if (cmbClassroom.SelectedValue != null && cmbClassroom.SelectedIndex >= 0)
                {
                    classroomID = Convert.ToInt32(cmbClassroom.SelectedValue);
                }

                int openSeats = ParseIntFromTextBox(txtOpenSeats, "Open Seats");
                int maxSeats = ParseIntFromTextBox(txtMaxSeats, "Max Seats");
                int adds = ParseIntFromTextBox(txtAdds, "Adds");
                int drops = ParseIntFromTextBox(txtDrops, "Drops");
                int waitlist = ParseIntFromTextBox(txtWaitList, "Wait List");

                decimal? matFeeAmt = ParseNullableDecimal(txtMaterialFeeAmount);
                decimal? bookFeeAmt = ParseNullableDecimal(txtBookFeeAmount);

                int newSectionID = DataImporter.AddSection(
                    (int)cmbCourse.SelectedValue,
                    (int)cmbInstructor.SelectedValue,
                    (int)cmbYear.SelectedValue,
                    (int)cmbTerm.SelectedValue,
                    (int)cmbSession.SelectedValue,
                    classroomID,
                    txtSectionNumber.Text.Trim(),
                    txtDay.Text.Trim(),
                    startTime,
                    endTime,
                    openSeats,
                    maxSeats,
                    adds,
                    drops,
                    waitlist,
                    txtMoodleName.Text.Trim(),
                    string.IsNullOrWhiteSpace(txtMaterialFee.Text) ? null : txtMaterialFee.Text.Trim(),
                    matFeeAmt,
                    string.IsNullOrWhiteSpace(txtBookFee.Text) ? null : txtBookFee.Text.Trim(),
                    bookFeeAmt
                );

                MessageBox.Show("Section added. New SectionID: " + newSectionID);
                LoadSections();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding section: " + ex.Message);
            }
        }

        // ------------- UPDATE SECTION ----------------

        private void btnEditSection_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSectionID.Text))
            {
                MessageBox.Show("Select a section to update.");
                return;
            }

            try
            {
                if (!TimeSpan.TryParse(txtStartTime.Text.Trim(), out TimeSpan startTime) ||
                    !TimeSpan.TryParse(txtEndTime.Text.Trim(), out TimeSpan endTime))
                {
                    MessageBox.Show("Invalid time format. Use HH:mm.");
                    return;
                }

                int sectionID = int.Parse(txtSectionID.Text);

                int? classroomID = null;
                if (cmbClassroom.SelectedValue != null && cmbClassroom.SelectedIndex >= 0)
                {
                    classroomID = Convert.ToInt32(cmbClassroom.SelectedValue);
                }

                int openSeats = ParseIntFromTextBox(txtOpenSeats, "Open Seats");
                int maxSeats = ParseIntFromTextBox(txtMaxSeats, "Max Seats");
                int adds = ParseIntFromTextBox(txtAdds, "Adds");
                int drops = ParseIntFromTextBox(txtDrops, "Drops");
                int waitlist = ParseIntFromTextBox(txtWaitList, "Wait List");

                decimal? matFeeAmt = ParseNullableDecimal(txtMaterialFeeAmount);
                decimal? bookFeeAmt = ParseNullableDecimal(txtBookFeeAmount);

                DataImporter.UpdateSection(
                    sectionID,
                    (int)cmbCourse.SelectedValue,
                    (int)cmbInstructor.SelectedValue,
                    (int)cmbYear.SelectedValue,
                    (int)cmbTerm.SelectedValue,
                    (int)cmbSession.SelectedValue,
                    classroomID,
                    txtSectionNumber.Text.Trim(),
                    txtDay.Text.Trim(),
                    startTime,
                    endTime,
                    openSeats,
                    maxSeats,
                    adds,
                    drops,
                    waitlist,
                    txtMoodleName.Text.Trim(),
                    string.IsNullOrWhiteSpace(txtMaterialFee.Text) ? null : txtMaterialFee.Text.Trim(),
                    matFeeAmt,
                    string.IsNullOrWhiteSpace(txtBookFee.Text) ? null : txtBookFee.Text.Trim(),
                    bookFeeAmt
                );

                MessageBox.Show("Section updated.");
                LoadSections();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating section: " + ex.Message);
            }
        }

        // ------------- DELETE SECTION ----------------

        private void btnDeleteSection_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSectionID.Text))
            {
                MessageBox.Show("Select a section to delete.");
                return;
            }

            int id = int.Parse(txtSectionID.Text);

            if (MessageBox.Show("Are you sure you want to delete this section?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    DataImporter.DeleteSection(id);
                    MessageBox.Show("Section deleted.");
                    LoadSections();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting section: " + ex.Message);
                }
            }
        }

        // ------------- REFRESH BUTTON ----------------

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSections();
        }

        private void AdminHomeBt_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "AdminLogin");
        }

        private void btnSearchSection_Click(object sender, EventArgs e)
        {
            string term = txtSearchMoodle.Text.Trim();

            if (string.IsNullOrWhiteSpace(term))
            {
                MessageBox.Show("Enter a Moodle name (or partial name) to search.");
                return;
            }

            DataTable results = DataImporter.SearchCourseSectionsByMoodle(term);

            if (results.Rows.Count == 0)
            {
                MessageBox.Show("No matching sections found.");
            }

            dgvSections.DataSource = results;

        }

        private void ReturnToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationClass.NavigateTo(this, "Form1");
        }
    }
}
