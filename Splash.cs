using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class Splash : Form
    {
        public Splash()
        {
            InitializeComponent();
        }

        int startpoint = 0;

        private void Splash_Load(object sender, EventArgs e)
        {
            timer1.Interval = 50; // प्रोग्रेस बारের গতি নিয়ন্ত্রণ করে (চাইলে কম/বেशি করুন)
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            startpoint += 1;
            progressBar1.Value = startpoint;

            if (startpoint >= 100)
            {
                timer1.Stop();
                progressBar1.Value = 0;

                Form1 login = new Form1();
                login.Show();
                this.Hide();
            }
        }
    }
}