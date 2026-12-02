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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace SmartLaundry
{
    public partial class Form13 : Form
    {
        string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";
        string username = "";
        public Form13(string loggedInUsername)
        {
            InitializeComponent();
            username = loggedInUsername;
            LoadRentals();
        }

        private void LoadRentals()
        {
            string query = @"SELECT ItemName, Quantity, RentalDate, ReturnDate, RentalCost, DepositAmount, Status, CreatedAt
                             FROM rentals
                             WHERE CustomerUsername = @Username";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                DataTable table = new DataTable();
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                table.Load(reader);

                dataGridView1.DataSource = table;
            }
        }

        private void Form13_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3(username);
            this.Hide();
            f3.Show();
        }
    }
}
