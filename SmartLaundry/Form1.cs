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

namespace SmartLaundry
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        bool CheckLogin(SqlConnection conn, string table, string username, string password)
        {
            string q = $"SELECT COUNT(*) FROM {table} WHERE username=@u AND password COLLATE SQL_Latin1_General_CP1_CS_AS=@p";
            using (SqlCommand cmd = new SqlCommand(q, conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;



            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both Username and Password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";



            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // ADMIN
                if (CheckLogin(connection, "admin", username, password))
                {
                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Form6 f6 = new Form6(username);
                    this.Hide();
                    f6.Show();
                }
                //STAFF
                else if (CheckLogin(connection, "staff", username, password))
                {
                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Form7 f7 = new Form7(username);
                    this.Hide();
                    f7.Show();
                }

                //Custoemer Dashboard
                else if (CheckLogin(connection, "customer", username, password))
                {
                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Form3 f3 = new Form3(username);
                    this.Hide();
                    f3.Show();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.");
                }

            }




        }

        //REGISTER
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Form2 f2 = new Form2();
            f2.Show();

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }


        //Password Reset
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Form4 f4 = new Form4();
            f4.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
