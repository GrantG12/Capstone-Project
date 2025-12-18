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
    public partial class AdminClassroomManagement : Form
    {
        public AdminClassroomManagement()
        {
            InitializeComponent();
        }

        private void label43_Click(object sender, EventArgs e)
        {

        }

        private void btnSearchClassroom_Click(object sender, EventArgs e)
        {
            string term = txtSearchClassroom.Text.Trim();

            if (string.IsNullOrWhiteSpace(term))
            {
                MessageBox.Show("Enter something to search.");
                return;
            }

            dgvClassrooms.DataSource = DataImporter.SearchClassrooms(term);
        }

        private void AdminClassroomManagement_Load(object sender, EventArgs e)
        {
            LoadClassrooms();
            dgvClassrooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClassrooms.MultiSelect = false;
        }
        private void LoadClassrooms()
        {
            dgvClassrooms.DataSource = DataImporter.GetAllClassrooms();
            dgvClassrooms.ClearSelection();
            lbClassroomID.Text = "";
            txtBuilding.Text = "";
            txtRoomNumber.Text = "";
        }

        private void btnAddClassroom_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuilding.Text) ||
                string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                MessageBox.Show("Building and Room Number are required.");
                return;
            }

            int newID = DataImporter.AddClassroom(
                txtBuilding.Text.Trim(),
                txtRoomNumber.Text.Trim()
            );

            lbClassroomID.Text = newID.ToString();
            LoadClassrooms();
            MessageBox.Show("Classroom added!");
        }

        private void btnEditClassroom_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(lbClassroomID.Text))
            {
                MessageBox.Show("Select a classroom first.");
                return;
            }

            int id = int.Parse(lbClassroomID.Text);

            DataImporter.UpdateClassroom(id,
                txtBuilding.Text.Trim(),
                txtRoomNumber.Text.Trim()
            );

            LoadClassrooms();
            MessageBox.Show("Classroom updated!");
        }

        private void btnDeleteClassroom_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(lbClassroomID.Text))
            {
                MessageBox.Show("Select a classroom first.");
                return;
            }

            int id = int.Parse(lbClassroomID.Text);

            if (MessageBox.Show("Are you sure?", "Confirm Delete",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DataImporter.DeleteClassroom(id);
                LoadClassrooms();
            }
        }


        private void btnRefreshClassroom_Click_1(object sender, EventArgs e)
        {
            LoadClassrooms();
        }

        private void dgvClassrooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvClassrooms.Rows[e.RowIndex];

                lbClassroomID.Text = row.Cells["ClassroomID"].Value.ToString();
                txtBuilding.Text = row.Cells["Building"].Value.ToString();
                txtRoomNumber.Text = row.Cells["RoomNumber"].Value.ToString();
            }
        }

        private void AdminHomeBt_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "AdminLogin");
        }

        private void ReturnToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationClass.NavigateTo(this, "Form1");
        }

    }
}
