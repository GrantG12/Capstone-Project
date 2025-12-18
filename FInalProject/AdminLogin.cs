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
    public partial class AdminLogin : Form
    {
        public AdminLogin()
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
            NavigationClass.NavigateTo(this, "AdminCourseMan");
        }

        private void EnrollmentMan_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "AdminEnrollmentManagement");

        }

        private void ReturnToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationClass.NavigateTo(this, "Form1");
        }

        private void btnClassrooms_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "AdminClassroomManagement");

        }

        private void btnCourseSections_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "AdminCourseSectionManagement");

        }

        private void btnPrerequisites_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "AdminPrerequisitesManagement");

        }

        private void btnPrograms_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "AdminProgramManagement");

        }
    }
}
