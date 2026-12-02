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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SmartLaundry
{
    public partial class Form12 : Form
    {


        private string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";
        private string tableName;
        private string username;
        private string oldPassword;

        public Form12(string userType, string username, string password)
        {
            InitializeComponent();
            this.tableName = userType;
            this.username = username;
            this.oldPassword = password;
        }

        private void Form12_Load(object sender, EventArgs e)
        {

            textBox1.Text = username;       
            textBox2.Text = oldPassword;

            textBox1.ReadOnly = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this staff?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            string query = $@"UPDATE {tableName} SET Password = @Password WHERE Username = @Username";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", textBox2.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("User updated successfully.");
            this.Close();
        }
    }
}
