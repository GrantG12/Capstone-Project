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
    public partial class StudentViewSchedule : Form
    {
        private int _studentID;
        public StudentViewSchedule(int studentID)
        {
            InitializeComponent();
            _studentID = studentID;
        }

        private void StudentViewSchedule_Load(object sender, EventArgs e)
        {
            dgvSchedule.DataSource = DataImporter.GetStudentSchedule(_studentID);
        }

        private void InstructorHomebtn_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "StudentLogin", Form1.LoggedInUserID);
        }
    }
}
