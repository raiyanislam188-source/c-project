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

namespace HospitalManagementSystem
{
    public partial class Patient : Form
    {
        private const string ConnectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=KurilHospitalManagementSystem;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public Patient()
        {
            InitializeComponent();
            PatientGV.CellClick += PatientGv_CellContentClick;
        }

        void populate()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    string query = "SELECT patid, PatName, patAdress, pathone, PatAge, patGender, PatBlood, PatDisease FROM PatientTbl";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    PatientGV.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        private void Patient_Load(object sender, EventArgs e)
        {
            populate();
        }

        private bool ValidateInputs()
        {
            if (PatId.Text.Trim() == "" || PatName.Text.Trim() == "" || PatAd.Text.Trim() == "" ||
                PatPhone.Text.Trim() == "" || PatAge.Text.Trim() == "" || MajorTb.Text.Trim() == "" ||
                GenderCb.SelectedItem == null || Bloodcb.SelectedItem == null)
            {
                MessageBox.Show("No empty field accepted");
                return false;
            }

            int number;
            if (!int.TryParse(PatId.Text, out number))
            {
                MessageBox.Show("Patient id must be a number");
                return false;
            }

            if (!int.TryParse(PatAge.Text, out number) || number < 0 || number > 150)
            {
                MessageBox.Show("Enter a valid age");
                return false;
            }

            return true;
        }

        private void AddParameters(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@id", int.Parse(PatId.Text));
            cmd.Parameters.AddWithValue("@name", PatName.Text.Trim());
            cmd.Parameters.AddWithValue("@address", PatAd.Text.Trim());
            cmd.Parameters.AddWithValue("@phone", PatPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@age", int.Parse(PatAge.Text));
            cmd.Parameters.AddWithValue("@gender", GenderCb.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@blood", Bloodcb.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@disease", MajorTb.Text.Trim());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO PatientTbl (patid, PatName, patAdress, pathone, PatAge, patGender, PatBlood, PatDisease)
                      VALUES (@id, @name, @address, @phone, @age, @gender, @blood, @disease)", conn))
                {
                    AddParameters(cmd);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Patient successfully added");
                populate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add Error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                int rows;

                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE PatientTbl SET
                      PatName = @name, patAdress = @address, pathone = @phone, PatAge = @age,
                      patGender = @gender, PatBlood = @blood, PatDisease = @disease
                      WHERE patid = @id", conn))
                {
                    AddParameters(cmd);
                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }

                MessageBox.Show(rows > 0 ? "Patient successfully updated" : "No patient found with this id");
                populate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(PatId.Text, out id))
            {
                MessageBox.Show("Enter a valid patient id");
                return;
            }

            if (MessageBox.Show("Delete this patient?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                int rows;

                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM PatientTbl WHERE patid = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }

                MessageBox.Show(rows > 0 ? "Patient successfully deleted" : "No patient found with this id");
                populate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
        }

        private void PatientGv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || PatientGV.Rows[e.RowIndex].IsNewRow)
                return;

            DataGridViewRow row = PatientGV.Rows[e.RowIndex];

            PatId.Text = row.Cells["patid"].Value?.ToString() ?? "";
            PatName.Text = row.Cells["PatName"].Value?.ToString() ?? "";
            PatAd.Text = row.Cells["patAdress"].Value?.ToString() ?? "";
            PatPhone.Text = row.Cells["pathone"].Value?.ToString() ?? "";
            PatAge.Text = row.Cells["PatAge"].Value?.ToString() ?? "";
            MajorTb.Text = row.Cells["PatDisease"].Value?.ToString() ?? "";

            GenderCb.SelectedIndex = -1;
            GenderCb.Text = row.Cells["patGender"].Value?.ToString() ?? "";

            Bloodcb.SelectedIndex = -1;
            Bloodcb.Text = row.Cells["PatBlood"].Value?.ToString() ?? "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Home h = new Home();
            h.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}