using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SmartLaundry
{
    public partial class Form7 : Form
    {
        private string loggedInUsername;
        private string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";

        public Form7(string username = "")
        {
            InitializeComponent();
            loggedInUsername = username;
            label1.Text = $"👷 Staff: {loggedInUsername}";

            LoadMyOrders();
            LoadMyRentals();
            LoadStats();
        }






        // ..................Orders Tab.....................

        private void LoadMyOrders()
        {
            string query = @"SELECT OrderId, CustomerUsername, Phone, Address, Items, PickupDate, PaymentMethod, TotalPrice, Status, CreatedAt 
                             FROM orders 
                             WHERE AssignedStaff = @Staff 
                             ORDER BY CreatedAt DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Staff", loggedInUsername);
                    con.Open();

                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void LoadStats()
        {
            string query = @"SELECT 
                                (SELECT COUNT(*) FROM orders WHERE AssignedStaff = @Staff) as Total,
                                (SELECT COUNT(*) FROM orders WHERE AssignedStaff = @Staff AND Status = 'Assigned') as Pending,
                                (SELECT COUNT(*) FROM orders WHERE AssignedStaff = @Staff AND Status = 'Delivered') as Done";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Staff", loggedInUsername);
                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        int total = Convert.ToInt32(reader["Total"]);
                        int pending = Convert.ToInt32(reader["Pending"]);
                        int done = Convert.ToInt32(reader["Done"]);

                        label2.Text = $"📦 Total: {total} | ⏳ Pending: {pending} | ✅ Done: {done}";
                    }
                }
            }
        }

        //logout
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button8.Enabled = false;

            if (dataGridView1.SelectedRows.Count == 0)
                return;

            // Get selected order info
            string status = dataGridView1.SelectedRows[0].Cells["Status"].Value?.ToString() ?? "";
            string paymentMethod = dataGridView1.SelectedRows[0].Cells["PaymentMethod"].Value?.ToString() ?? "";

            // Enable the right button based on current status
            switch (status)
            {
                case "Assigned":
                    button3.Enabled = true;   
                    break;

                case "Picked Up":
                    button4.Enabled = true;   
                    break;

                case "Processing":
                    button5.Enabled = true;   
                    break;

                case "Completed":
                    button6.Enabled = true;   
                    break;

                case "In Delivery":
                    // Check payment method
                    if (paymentMethod == "Cash on Delivery")
                        button7.Enabled = true;   
                    else
                        button8.Enabled = true;   
                    break;

                case "Payment Collected":
                    button8.Enabled = true;   
                    break;
            }
        }

        private void UpdateOrderStatus(string newStatus, string message)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["OrderId"].Value);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE orders SET Status = @Status WHERE OrderId = @OrderId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadMyOrders();
        }


        //btns
        private void button3_Click(object sender, EventArgs e)
        {
            UpdateOrderStatus("Picked Up", "Clothes picked up from customer!");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            UpdateOrderStatus("Processing", "Processing started!");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            UpdateOrderStatus("Completed", "Processing completed!");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            UpdateOrderStatus("In Delivery", "Order out for delivery!");
        }

        //collect payment btn
        private void button7_Click(object sender, EventArgs e)
        {
            decimal total = Convert.ToDecimal(dataGridView1.SelectedRows[0].Cells["TotalPrice"].Value);
            UpdateOrderStatus("Payment Collected", $"Payment of ৳{total} collected!");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            UpdateOrderStatus("Delivered", "Order delivered successfully!");
        }













        //...............Rental Tab................

        private void LoadMyRentals()
        {
            // Get all rentals
            string query = @"SELECT RentalId, CustomerUsername, Phone, Address, ItemName, 
                                    Quantity, RentalDate, ReturnDate, RentalCost, DepositAmount, Status, CreatedAt 
                             FROM rentals 
                             WHERE AssignedStaff = @Staff 
                             ORDER BY CreatedAt DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Staff", loggedInUsername);
                    con.Open();

                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView3.DataSource = dt;
                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                flowLayoutPanel1.Visible = true;
                panel1.Visible = false;
            }
            else
            {
                flowLayoutPanel1.Visible = false;
                panel1.Visible = true;
            }
        }

        private void dataGridView3_SelectionChanged(object sender, EventArgs e)
        {
            button9.Enabled = false;
            button10.Enabled = false;

            if (dataGridView3.SelectedRows.Count == 0)
                return;

            string status = dataGridView3.SelectedRows[0].Cells["Status"].Value?.ToString() ?? "";

            if (status == "Assigned")
                button9.Enabled = true;
            else if (status == "Rented")
                button10.Enabled = true;
        }


        //deliver and collect deposit btn
        private void button9_Click(object sender, EventArgs e)
        {
            // Deliver item & collect deposit
            if (dataGridView3.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a rental.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rentalId = Convert.ToInt32(dataGridView3.SelectedRows[0].Cells["RentalId"].Value);
            string itemName = dataGridView3.SelectedRows[0].Cells["ItemName"].Value.ToString();
            decimal deposit = Convert.ToDecimal(dataGridView3.SelectedRows[0].Cells["DepositAmount"].Value);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE rentals SET Status = 'Rented' WHERE RentalId = @Id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", rentalId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show($"Item '{itemName}' delivered!\nDeposit ৳{deposit} collected.", 
                           "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadMyRentals();
        }


        //mark return btn
        private void button10_Click(object sender, EventArgs e)
        {
            // Mark item as returned & add back to inventory
            if (dataGridView3.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a rental.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rentalId = Convert.ToInt32(dataGridView3.SelectedRows[0].Cells["RentalId"].Value);
            string itemName = dataGridView3.SelectedRows[0].Cells["ItemName"].Value.ToString();
            decimal deposit = Convert.ToDecimal(dataGridView3.SelectedRows[0].Cells["DepositAmount"].Value);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // rental update
                string query1 = "UPDATE rentals SET Status = 'Returned' WHERE RentalId = @Id";
                using (SqlCommand cmd = new SqlCommand(query1, con))
                {
                    cmd.Parameters.AddWithValue("@Id", rentalId);
                    cmd.ExecuteNonQuery();
                }

                // inventory update
                string query2 = "UPDATE rental_inventory SET AvailableQuantity = AvailableQuantity + 1 WHERE ItemName = @Name";
                using (SqlCommand cmd = new SqlCommand(query2, con))
                {
                    cmd.Parameters.AddWithValue("@Name", itemName);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show($"Item '{itemName}' returned!\nDeposit ৳{deposit} given back.",
                               "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMyRentals();
            }
        }
    }
}
