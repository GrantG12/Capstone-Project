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
    public partial class StudentVIewPrerequisites : Form
    {
        public StudentVIewPrerequisites()
        {
            InitializeComponent();
        }

        private void StudentVIewPrerequisites_Load(object sender, EventArgs e)
        {

            try
            {
                dgvPrereqs.DataSource = DataImporter.GetAllPrerequisites();
                dgvPrereqs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvPrereqs.ReadOnly = true;
                dgvPrereqs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPrereqs.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading prerequisites:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InstructorHomebtn_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "StudentLogin", Form1.LoggedInUserID);

        }
    }
}
