using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SmartLaundry
{
    public partial class Form14 : Form
    {
        string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";

        public Form14()
        {
            InitializeComponent();
            LoadFinanceData();
        }

        private void LoadFinanceData()
        {
            decimal laundryIncome = 0;
            decimal rentalIncome = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT SUM(TotalPrice) FROM orders WHERE Status = 'Delivered'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        laundryIncome = Convert.ToDecimal(result);
                    }
                }
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT SUM(RentalCost) FROM rentals WHERE Status = 'Returned'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        rentalIncome = Convert.ToDecimal(result);
                    }
                }
            }

            decimal totalIncome = laundryIncome + rentalIncome;

            label2.Text = "TK " + laundryIncome.ToString("N2");
            label4.Text = "TK " + rentalIncome.ToString("N2");
            label6.Text = "TK " + totalIncome.ToString("N2");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT OrderId, CustomerUsername, Items, TotalPrice, Status FROM orders WHERE Status = 'Delivered'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT RentalId, CustomerUsername, ItemName, RentalCost, Status FROM rentals WHERE Status = 'Returned'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView2.DataSource = dt;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form6 f6 = new Form6();
            f6.Show();
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
