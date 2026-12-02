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
    public partial class Form4 : Form
    {

        
        string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string newpass = textBox2.Text.Trim();
            string confirmpass = textBox3.Text.Trim();
            string ans = textBox4.Text.Trim();


            //checking if any field is empty
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(newpass) || string.IsNullOrWhiteSpace(confirmpass) || string.IsNullOrWhiteSpace(ans))
            {
                MessageBox.Show("All fields must be filled out.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (newpass != confirmpass)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string query = "UPDATE customer SET Password = @Password WHERE Username = @Username AND SecurityAnswer = @SecurityAnswer";



            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", newpass);
                    command.Parameters.AddWithValue("@SecurityAnswer", ans);



                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();



                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Pass updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        Form1 f1 = new Form1();
                        f1.Show();
                    }
                    else
                    {
                        MessageBox.Show("Incorrect Username or Security Answer!! No password was updated. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
