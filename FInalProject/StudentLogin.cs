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
    public partial class StudentLogin : Form
    {
        private int _studentID;
        public StudentLogin(int studentID)
        {
            InitializeComponent();
            _studentID = studentID;
        }

        private void btnStudentViewSchedule_Click(object sender, EventArgs e)
        { 
            StudentViewSchedule f = new StudentViewSchedule(_studentID);
            f.Show();
            this.Close();

        }

        private void btnStudentViewPrerequisites_Click(object sender, EventArgs e)
        {

            StudentVIewPrerequisites f = new StudentVIewPrerequisites();
            f.Show();
            this.Close();

        }

        private void btnStudentEnrollmentForm_Click(object sender, EventArgs e)
        {
            StudentEnrollmentForm f = new StudentEnrollmentForm(_studentID);
            f.Show();
            this.Close();


        }

        private void StudentHomeBt_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "StudentLogin", Form1.LoggedInUserID);


        }

        private void StudentLogin_Load(object sender, EventArgs e)
        {

        }

        private void ReturnToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationClass.NavigateTo(this, "Form1");
        }
    }
}
