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

namespace SmartLaundry
{
    public partial class Form3 : Form
    {
        private string loggedInUsername;

        public Form3(string username = "")
        {
            InitializeComponent();
            loggedInUsername = username;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form5 f5 = new Form5(loggedInUsername);
            f5.Show();
        }
        

        private void button3_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form10 f10 = new Form10(loggedInUsername);
            f10.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form9 f9 = new Form9(loggedInUsername);
            f9.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13(loggedInUsername);
            f13.Show();
            this.Hide();
        }
    }
}
