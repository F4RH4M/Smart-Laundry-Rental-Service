using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartLaundry
{
    public partial class Form10 : Form
    {
        string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";
        string username = "";

        // REQUIRED for designer
        public Form10()
        {
            InitializeComponent();
        }

        // Used when opening from Form3
        public Form10(string loggedInUsername)
        {
            InitializeComponent();
            username = loggedInUsername;
            LoadOrders();
        }

        // REQUIRED because designer already wired it
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void LoadOrders()
        {
            string query = @"SELECT OrderId, Items, PickupDate, Status, TotalPrice
                             FROM orders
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

        private void button1_Click(object sender, EventArgs e)
        {

            Form3 f3 = new Form3(username);
            this.Hide();
            f3.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
