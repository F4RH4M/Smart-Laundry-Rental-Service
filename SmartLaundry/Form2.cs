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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";

            string name = textBox1.Text.Trim();
            string username = textBox2.Text.Trim();
            string phone = textBox3.Text.Trim();
            string address = textBox4.Text.Trim();
            string password = textBox5.Text.Trim();
            string confirmpassword = textBox6.Text.Trim();
            string ans = textBox7.Text.Trim();


            //check if any field is empty
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(address) || 
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmpassword) || string.IsNullOrWhiteSpace(ans))
            {
                MessageBox.Show("All fields must be filled out.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // doesn't allow to create a username starting with admin_ or staff_
            if (username.StartsWith("admin_") || username.StartsWith("staff_"))
            {
                MessageBox.Show("This username format is not allowed.", "Invalid Username", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                return;
            }


            //checking if pass and confirm pass same or not
            if (password != confirmpassword)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //taking all the username and stoping duplicate
            string checkQuery = "SELECT COUNT(*) FROM customer WHERE Username = @Username";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand checkCmd = new SqlCommand(checkQuery, connection);
                checkCmd.Parameters.AddWithValue("@Username", username);

                connection.Open();
                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    MessageBox.Show("Username already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }




            //adding new customer in database

            string query = "INSERT INTO customer (Name, Username, Phone, Address, Password, SecurityAnswer) VALUES (@Name, @Username, @Phone, @Address, @Password, @SecurityAnswer)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Phone", phone);
                    command.Parameters.AddWithValue("@Address", address);
                    command.Parameters.AddWithValue("@Password", password);
                    command.Parameters.AddWithValue("@SecurityAnswer", ans);
                    


                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Profile created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        Form1 f1 = new Form1();
                        f1.Show();
                    }
                    else
                    {
                        MessageBox.Show("Failed to create the profile. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
        }
    }
}
