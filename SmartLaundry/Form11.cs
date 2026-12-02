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
    public partial class Form11 : Form
    {
        private string connectionString =
            "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";

        private string tableName;
        private string username;

        private string oldName;
        private string oldPhone;
        private string oldAddress;
        private string oldPassword;
        private string oldSecurity;

        public Form11(string userType, string name, string username, string phone, string address, string password, string security)
        {
            InitializeComponent();

            tableName = userType;
            this.username = username;

            oldName = name;
            oldPhone = phone;
            oldAddress = address;
            oldPassword = password;
            oldSecurity = security;
        }



        private void Form11_Load_1(object sender, EventArgs e)
        {
            textBox1.Text = oldName;       
            textBox2.Text = username;      
            textBox3.Text = oldPhone;      
            textBox4.Text = oldAddress;    
            textBox5.Text = oldPassword;   
            textBox6.Text = oldSecurity;   

            
            textBox2.ReadOnly = true;
        }


        // update button
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "")
            {
                MessageBox.Show("All fields are required.");
                return;
            }


            //confirmation
            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this user?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            string query = $"UPDATE {tableName} SET Name=@Name, Phone=@Phone, Address=@Address, Password=@Password, SecurityAnswer=@Security WHERE Username=@Username";


            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Name", textBox1.Text);
                cmd.Parameters.AddWithValue("@Phone", textBox3.Text);
                cmd.Parameters.AddWithValue("@Address", textBox4.Text);
                cmd.Parameters.AddWithValue("@Password", textBox5.Text);
                cmd.Parameters.AddWithValue("@Security", textBox6.Text);
                cmd.Parameters.AddWithValue("@Username", username);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("User updated successfully.");
            this.Close();
        }

        
    }
}
