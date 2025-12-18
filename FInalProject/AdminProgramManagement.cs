using FInalProject;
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
    public partial class AdminProgramManagement : Form
    {
        public AdminProgramManagement()
        {
            InitializeComponent();
        }

        private void AdminHomeBt_Click(object sender, EventArgs e)
        {
            NavigationClass.NavigateTo(this, "AdminLogin");
        }

        private void AdminProgramManagement_Load(object sender, EventArgs e)
        {
            LoadPrograms();
            dgvPrograms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrograms.MultiSelect = false;
        }

        private void LoadPrograms()
        {
            dgvPrograms.DataSource = DataImporter.GetAllPrograms();
            dgvPrograms.ClearSelection();
            txtProgramID.Text = "";
            txtProgramName.Text = "";
        }

        private void btnAddProgram_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProgramName.Text))
            {
                MessageBox.Show("Enter a program name.");
                return;
            }

            int newID = DataImporter.AddProgram(txtProgramName.Text.Trim());
            txtProgramID.Text = newID.ToString();

            LoadPrograms();
            MessageBox.Show("Program added!");
        }

        private void btnEditProgram_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProgramID.Text))
            {
                MessageBox.Show("Select a program to edit.");
                return;
            }

            int id = int.Parse(txtProgramID.Text);
            DataImporter.UpdateProgram(id, txtProgramName.Text.Trim());

            LoadPrograms();
            txtProgramID.Text = id.ToString();

            MessageBox.Show("Program updated!");
        }

        private void btnDeleteProgram_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProgramID.Text))
            {
                MessageBox.Show("Select a program to delete.");
                return;
            }

            int id = int.Parse(txtProgramID.Text);

            if (MessageBox.Show("Are you sure?", "Confirm Delete",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DataImporter.DeleteProgram(id);
                LoadPrograms();
            }
        }

        private void btnSearchProgram_Click_1(object sender, EventArgs e)
        {
            string term = txtSearchProgram.Text.Trim();

            if (string.IsNullOrWhiteSpace(term))
            {
                MessageBox.Show("Enter a search keyword.");
                return;
            }

            dgvPrograms.DataSource = DataImporter.SearchPrograms(term);
        }

        private void btnRefreshProgram_Click_1(object sender, EventArgs e)
        {
            LoadPrograms();
        }

        private void dgvPrograms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPrograms.Rows[e.RowIndex];

                txtProgramID.Text = row.Cells["ProgramID"].Value.ToString();
                txtProgramName.Text = row.Cells["ProgramName"].Value.ToString();
            }
        }

    }
}
