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
    public partial class Form9 : Form
    {
        private string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";
        private string loggedInUsername;
        private decimal rentalCost = 0;


        public Form9(string username = "")
        {
            InitializeComponent();
            loggedInUsername = username;
            dateTimePicker1.MinDate = DateTime.Today;
            dateTimePicker2.MinDate = DateTime.Today.AddDays(1);
            dateTimePicker2.Value = DateTime.Today.AddDays(1);
            LoadRentalInventory();
        }

        private void LoadRentalInventory()
        {
            string query = @"SELECT ItemId, ItemName, Category, Description, AvailableQuantity, PricePerDay, DepositAmount 
                            FROM rental_inventory 
                            WHERE AvailableQuantity > 0
                            ORDER BY Category, ItemName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    dataGridView1.DataSource = dataTable;
                }
            }
        }

        private void CalculatePrice()
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            decimal pricePerDay = Convert.ToDecimal(dataGridView1.SelectedRows[0].Cells["PricePerDay"].Value);
            decimal deposit = Convert.ToDecimal(dataGridView1.SelectedRows[0].Cells["DepositAmount"].Value);

            int days = (dateTimePicker2.Value.Date - dateTimePicker1.Value.Date).Days;

            rentalCost = pricePerDay * days;


            label5.Text = $"Days: {days}";
            label6.Text = $"Price: ৳{pricePerDay} per day × {days} days = ৳{rentalCost}";
            label7.Text = $"Deposit: ৳{deposit} (Refundable) | Total: ৳{rentalCost + deposit}";
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker2.Value <= dateTimePicker1.Value)
            {
                dateTimePicker2.Value = dateTimePicker1.Value.AddDays(1);
            }
            CalculatePrice();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker2.Value <= dateTimePicker1.Value)
            {
                dateTimePicker2.Value = dateTimePicker1.Value.AddDays(1);
            }
            CalculatePrice();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to rent.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter your phone number and address.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string itemName = dataGridView1.SelectedRows[0].Cells["ItemName"].Value.ToString();
            int itemId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ItemId"].Value);
            decimal deposit = Convert.ToDecimal(dataGridView1.SelectedRows[0].Cells["DepositAmount"].Value);
            DateTime rentalDate = dateTimePicker1.Value.Date;
            DateTime returnDate = dateTimePicker2.Value.Date;
            string phone = textBox1.Text.Trim();
            string address = textBox2.Text.Trim();

            // Query 1: Insert rental order
            string insertQuery = @"INSERT INTO rentals (CustomerUsername, Phone, Address, ItemName, Quantity, RentalDate, ReturnDate, DepositAmount, RentalCost, Status, CreatedAt)
                                  VALUES (@CustomerUsername, @Phone, @Address, @ItemName, 1, @RentalDate, @ReturnDate, @DepositAmount, @RentalCost, 'Reserved', GETDATE())";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@CustomerUsername", loggedInUsername);
                    command.Parameters.AddWithValue("@Phone", phone);
                    command.Parameters.AddWithValue("@Address", address);
                    command.Parameters.AddWithValue("@ItemName", itemName);
                    command.Parameters.AddWithValue("@RentalDate", rentalDate);
                    command.Parameters.AddWithValue("@ReturnDate", returnDate);
                    command.Parameters.AddWithValue("@DepositAmount", deposit);
                    command.Parameters.AddWithValue("@RentalCost", rentalCost);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }

            // Query 2: Update inventory (decrease available quantity)
            string updateInventory = @"UPDATE rental_inventory SET AvailableQuantity = AvailableQuantity - 1 WHERE ItemId = @ItemId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(updateInventory, connection))
                {
                    command.Parameters.AddWithValue("@ItemId", itemId);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show($"Rental order placed successfully!\n\nItem: {itemName}\nRental: {rentalDate:dd/MM/yyyy} to {returnDate:dd/MM/yyyy}\nDeposit: ৳{deposit}\n\nWe" +
                $" will contact you for delivery.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Hide();
            Form3 f3 = new Form3(loggedInUsername);
            f3.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 f3 = new Form3(loggedInUsername);
            f3.Show();
        }
    }
}
