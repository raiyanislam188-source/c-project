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
    public partial class Diagnosis : Form
    {
        public Diagnosis()
        {
            InitializeComponent();
            DiagnosisGV.CellClick += DiagnosisGV_CellClick;
        }

        string connStr = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=KurilHospitalManagementSystem;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        void populatecombo()
        {
            string sql = "select * from PatientTbl";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    try
                    {
                        conn.Open();
                        DataTable dt = new DataTable();
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            dt.Load(rdr);
                        }
                        PatientIdCb.ValueMember = "PatId";
                        PatientIdCb.DisplayMember = "PatId";
                        PatientIdCb.DataSource = dt;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        string patname;

        void fecthpatientname()
        {
            if (PatientIdCb.SelectedValue == null)
                return;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string mysql = "select * from PatientTbl where PatId=" + PatientIdCb.SelectedValue.ToString();
                    SqlCommand cmd = new SqlCommand(mysql, conn);
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    foreach (DataRow dr in dt.Rows)
                    {
                        patname = dr["PatName"].ToString();
                        PatientTb.Text = patname;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        void populate()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "SELECT * FROM DiagnosisTbl";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DiagnosisGV.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        Dictionary<string, string> GetDiagnosisColumns(SqlConnection conn)
        {
            List<string> dbCols = new List<string>();
            using (SqlCommand colCmd = new SqlCommand("SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DiagnosisTbl'", conn))
            using (SqlDataReader r = colCmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dbCols.Add(r[0].ToString());
                }
            }

            Dictionary<string, string> map = new Dictionary<string, string>();
            foreach (string col in dbCols)
            {
                string l = col.ToLower();
                if (l.Contains("sym") || l.Contains("sim"))
                    map["Symp"] = col;
                else if (l.Contains("med") || l.Contains("mad"))
                    map["Med"] = col;
                else if (l.Contains("date"))
                    map["Date"] = col;
                else if (l.Contains("diag") && l.Contains("id"))
                    map["DiagId"] = col;
                else if (l.Contains("pat") && l.Contains("id"))
                    map["PatId"] = col;
                else if (l.Contains("pat") && l.Contains("name"))
                    map["PatName"] = col;
                else if (l.Contains("diag"))
                    map["Diag"] = col;
            }
            return map;
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Home h = new Home();
            h.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (DiagId.Text == "" || MedicineTb.Text == "" || DiagnosisTb.Text == "" || PatientTb.Text == "" || SymptomTb.Text == "" || PatientIdCb.SelectedValue == null)
            {
                MessageBox.Show("No empty fill accepted");
            }
            else
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    try
                    {
                        conn.Open();
                        Dictionary<string, string> map = GetDiagnosisColumns(conn);

                        if (map.ContainsKey("DiagId"))
                        {
                            string idCol = map["DiagId"];
                            int currentId = 0;
                            int.TryParse(DiagId.Text.Trim(), out currentId);

                            bool exists = false;
                            using (SqlCommand chkCmd = new SqlCommand("SELECT COUNT(*) FROM DiagnosisTbl WHERE [" + idCol + "] = @Id", conn))
                            {
                                chkCmd.Parameters.AddWithValue("@Id", currentId);
                                exists = Convert.ToInt32(chkCmd.ExecuteScalar()) > 0;
                            }

                            if (exists)
                            {
                                int nextId = 1;
                                using (SqlCommand maxCmd = new SqlCommand("SELECT ISNULL(MAX(CAST([" + idCol + "] AS INT)), 0) + 1 FROM DiagnosisTbl", conn))
                                {
                                    nextId = Convert.ToInt32(maxCmd.ExecuteScalar());
                                }
                                DiagId.Text = nextId.ToString();
                            }
                        }

                        List<string> cols = new List<string>();
                        List<string> pars = new List<string>();
                        using (SqlCommand cmd = new SqlCommand())
                        {
                            cmd.Connection = conn;

                            if (map.ContainsKey("DiagId"))
                            {
                                cols.Add("[" + map["DiagId"] + "]");
                                pars.Add("@DiagId");
                                cmd.Parameters.AddWithValue("@DiagId", DiagId.Text.Trim());
                            }
                            if (map.ContainsKey("PatId"))
                            {
                                cols.Add("[" + map["PatId"] + "]");
                                pars.Add("@PatId");
                                cmd.Parameters.AddWithValue("@PatId", PatientIdCb.SelectedValue.ToString());
                            }
                            if (map.ContainsKey("PatName"))
                            {
                                cols.Add("[" + map["PatName"] + "]");
                                pars.Add("@PatName");
                                cmd.Parameters.AddWithValue("@PatName", PatientTb.Text);
                            }
                            if (map.ContainsKey("Symp"))
                            {
                                cols.Add("[" + map["Symp"] + "]");
                                pars.Add("@Symptom");
                                cmd.Parameters.AddWithValue("@Symptom", SymptomTb.Text);
                            }
                            if (map.ContainsKey("Diag"))
                            {
                                cols.Add("[" + map["Diag"] + "]");
                                pars.Add("@Diagnosis");
                                cmd.Parameters.AddWithValue("@Diagnosis", DiagnosisTb.Text);
                            }
                            if (map.ContainsKey("Med"))
                            {
                                cols.Add("[" + map["Med"] + "]");
                                pars.Add("@Medicines");
                                cmd.Parameters.AddWithValue("@Medicines", MedicineTb.Text);
                            }
                            if (map.ContainsKey("Date"))
                            {
                                cols.Add("[" + map["Date"] + "]");
                                pars.Add("@Date");
                                cmd.Parameters.AddWithValue("@Date", DateTime.Now.Date);
                            }

                            string query = "insert into DiagnosisTbl (" + string.Join(", ", cols) + ") values (" + string.Join(", ", pars) + ")";
                            cmd.CommandText = query;
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Diagnosis successfully added with ID: " + DiagId.Text);
                        populate();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void PatientIdCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            fecthpatientname();
        }

        private void Diagnosis_Load(object sender, EventArgs e)
        {
            populatecombo();
            populate();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DiagId.Text == "")
            {
                MessageBox.Show("Select a Diagnosis ID to delete");
                return;
            }

            DialogResult dr = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr != DialogResult.Yes)
                return;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    Dictionary<string, string> map = GetDiagnosisColumns(conn);
                    string idCol = map.ContainsKey("DiagId") ? map["DiagId"] : "DiagId";

                    string query = "DELETE FROM DiagnosisTbl WHERE [" + idCol + "] = @DiagId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DiagId", DiagId.Text);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Diagnosis successfully deleted");
                    DiagId.Text = "";
                    PatientTb.Text = "";
                    SymptomTb.Text = "";
                    DiagnosisTb.Text = "";
                    MedicineTb.Text = "";
                    populate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DiagId.Text == "" || MedicineTb.Text == "" || DiagnosisTb.Text == "" || PatientTb.Text == "" || SymptomTb.Text == "" || PatientIdCb.SelectedValue == null)
            {
                MessageBox.Show("No empty fill accepted");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    Dictionary<string, string> map = GetDiagnosisColumns(conn);
                    string idCol = map.ContainsKey("DiagId") ? map["DiagId"] : "DiagId";

                    List<string> sets = new List<string>();
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = conn;

                        if (map.ContainsKey("PatId"))
                        {
                            sets.Add("[" + map["PatId"] + "] = @PatId");
                            cmd.Parameters.AddWithValue("@PatId", PatientIdCb.SelectedValue.ToString());
                        }
                        if (map.ContainsKey("PatName"))
                        {
                            sets.Add("[" + map["PatName"] + "] = @PatName");
                            cmd.Parameters.AddWithValue("@PatName", PatientTb.Text);
                        }
                        if (map.ContainsKey("Symp"))
                        {
                            sets.Add("[" + map["Symp"] + "] = @Symptom");
                            cmd.Parameters.AddWithValue("@Symptom", SymptomTb.Text);
                        }
                        if (map.ContainsKey("Diag"))
                        {
                            sets.Add("[" + map["Diag"] + "] = @Diagnosis");
                            cmd.Parameters.AddWithValue("@Diagnosis", DiagnosisTb.Text);
                        }
                        if (map.ContainsKey("Med"))
                        {
                            sets.Add("[" + map["Med"] + "] = @Medicines");
                            cmd.Parameters.AddWithValue("@Medicines", MedicineTb.Text);
                        }
                        if (map.ContainsKey("Date"))
                        {
                            sets.Add("[" + map["Date"] + "] = @Date");
                            cmd.Parameters.AddWithValue("@Date", DateTime.Now.Date);
                        }

                        string query = "UPDATE DiagnosisTbl SET " + string.Join(", ", sets) + " WHERE [" + idCol + "] = @DiagId";
                        cmd.Parameters.AddWithValue("@DiagId", DiagId.Text);
                        cmd.CommandText = query;
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Diagnosis successfully updated");
                    populate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void DiagnosisGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = DiagnosisGV.Rows[e.RowIndex];
                foreach (DataGridViewColumn col in DiagnosisGV.Columns)
                {
                    string colName = col.Name.ToLower();
                    string cellVal = row.Cells[col.Index].Value != null ? row.Cells[col.Index].Value.ToString() : "";

                    if (colName.Contains("diag") && colName.Contains("id"))
                        DiagId.Text = cellVal;
                    else if (colName.Contains("pat") && colName.Contains("id"))
                        PatientIdCb.SelectedValue = cellVal;
                    else if (colName.Contains("pat") && colName.Contains("name"))
                        PatientTb.Text = cellVal;
                    else if (colName.Contains("sym") || colName.Contains("sim"))
                        SymptomTb.Text = cellVal;
                    else if (colName.Contains("med") || colName.Contains("mad"))
                        MedicineTb.Text = cellVal;
                    else if (colName.Contains("diag"))
                        DiagnosisTb.Text = cellVal;
                }
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            string summary = "Kuril Hospital Management System\n" +
                             "----------------------------------------\n" +
                             "Diagnosis ID : " + DiagId.Text + "\n" +
                             "Patient ID   : " + PatientIdCb.Text + "\n" +
                             "Patient Name : " + PatientTb.Text + "\n" +
                             "Symptoms     : " + SymptomTb.Text + "\n" +
                             "Diagnosis    : " + DiagnosisTb.Text + "\n" +
                             "Medicines    : " + MedicineTb.Text + "\n" +
                             "Date         : " + DateTime.Now.ToString("dd/MM/yyyy");

            e.Graphics.DrawString(
                summary,
                new Font("Century Gothic", 12, FontStyle.Regular),
                Brushes.Black,
                new Point(130, 130)
            );
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void label10_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void printPreviewControl1_Click(object sender, EventArgs e)
        {

        }
    }
}