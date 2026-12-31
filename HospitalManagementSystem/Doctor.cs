using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HospitalManagementSystem
{
    public partial class Doctor : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=KurilHospitalManagementSystem;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
        public Doctor()
        {
            InitializeComponent();
        }
        void populate()
        {
            conn.Open();
            string query = "select* from DoctorTbl";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            DoctorGV.DataSource =ds.Tables[0];
                
            conn.Close();   
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Home h = new Home();
            h.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (Docid.Text == "")
                MessageBox.Show("enter the doctor id ");
            else
            {
                conn.Open();
                string query = "delete from DoctorTbl where Docid =" + Docid.Text + "";
                SqlCommand cmd
                    = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("doctor successfully deleted");
                conn.Close();
                populate();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            conn.Open();
            string query="update DoctorTbl set DocName = '" + DocName.Text + "', DocExp = '" + DocExp.Text + "', DocPass = '" + DocPass.Text + "' where Docid = " + Docid.Text + "";
            SqlCommand cmd
                =new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Doctor successfully update");
            
            conn.Close ();
            populate();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Docid.Text == "" || DocName.Text == "" || DocPass.Text == "" || DocExp.Text == "")
                MessageBox.Show("No epmty fill accepted");
            else
            {
                conn.Open();
                string query = "insert into DoctorTbl values(" + Docid.Text + ",'" + DocName.Text + "','" + DocExp.Text + "','" + DocPass.Text + "')";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("doctor successfully added");
                conn.Close();
                populate();

            }
            
        }

        private void Doctor_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void DoctorGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex < 0 || e.RowIndex >= DoctorGV.Rows.Count)
                return;

            DataGridViewRow row = DoctorGV.Rows[e.RowIndex];

           
            if (row.Cells.Count >= 4)
            {
                Docid.Text = row.Cells[0].Value?.ToString() ?? "";
                DocName.Text = row.Cells[1].Value?.ToString() ?? "";
                DocExp.Text = row.Cells[2].Value?.ToString() ?? "";
                DocPass.Text = row.Cells[3].Value?.ToString() ?? "";
            }
        }
    }
}
