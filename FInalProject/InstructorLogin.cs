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
    public partial class InstructorLogin : Form
    {
        private int _userID;
        public InstructorLogin(int instructorID)
        {
            InitializeComponent();
            _userID = instructorID;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnViewSchedule_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "InstructorViewSchedule");
        }

        private void btnEnrolledStudents_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "InstructorEnrolledStudents");
        }

        private void InstructorHomebtn_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "InstructorLogin");

        }

        private void InstructorLogin_Load(object sender, EventArgs e)
        {
            LoadInstructorSections();
            dgvSections.DataSource = DataImporter.GetSectionsForInstructor(_userID);

        }
        private void LoadInstructorSections()
        {
            dgvSections.DataSource = DataImporter.GetSectionsForInstructor(_userID);
            dgvSections.ClearSelection();

            dgvSections.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSections.MultiSelect = false;
        }

        private void dgvSections_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int sectionID = Convert.ToInt32(dgvSections.Rows[e.RowIndex].Cells["SectionID"].Value);

            LoadSectionStudents(sectionID);
        }

        private void LoadSectionStudents(int sectionID)
        {
            dgvStudents.DataSource = DataImporter.GetEnrolledStudentsBySection(sectionID);
            dgvStudents.ClearSelection();
        }

        private void ReturnToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationClass.NavigateTo(this, "Form1");
        }
    }
}
