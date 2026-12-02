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
    public partial class Form6 : Form
    {
        private string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";
        private string loggedInUsername;

        public Form6(string username = "")
        {
            InitializeComponent();
            loggedInUsername = username;
            

            LoadOrders();
            LoadStaffList();
            LoadStats();
            LoadRentals();
            LoadStaffListForRentals();

            comboBox4.Items.Add("Select User");
            comboBox4.Items.Add("Customer");
            comboBox4.Items.Add("Staff");

            comboBox1.SelectedIndex = 0;
            comboBox5.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
            comboBox4.SelectedIndex = 0;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            



        }

        private void LoadOrders(string filterStatus = "All Orders")
        {
            string query = @"SELECT OrderId, CustomerUsername, Items, PickupDate, PaymentMethod, TotalPrice, Status, AssignedStaff, TransactionId, PaymentAccount, CreatedAt 
                            FROM orders 
                            ORDER BY CreatedAt DESC";

            if (filterStatus != "All Orders")
            {
                query = @"SELECT OrderId, CustomerUsername, Items, PickupDate, PaymentMethod, TotalPrice, Status, AssignedStaff,TransactionId, PaymentAccount, CreatedAt FROM orders WHERE Status = @Status ORDER BY CreatedAt DESC";
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (filterStatus != "All Orders")
                    {
                        command.Parameters.AddWithValue("@Status", filterStatus);
                    }

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    dataGridView1.DataSource = dataTable;
                }
            }
        }
        private void LoadStaffList()
        {
            comboBox2.Items.Clear();
            comboBox2.Items.Add("Select Staff");

            string query = "SELECT Username FROM staff";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        comboBox2.Items.Add(reader["Username"].ToString());
                    }
                }
            }

            comboBox2.SelectedIndex = 0;
        }


        private void LoadStats()
        {
            string query = @"SELECT 
                    (SELECT COUNT(*) FROM orders) as TotalOrders,
                    (SELECT COUNT(*) FROM orders WHERE Status = 'Pending') as PendingOrders,
                    (SELECT COUNT(*) FROM orders WHERE Status = 'Completed') as CompletedOrders";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        label2.Text = $"📊 Total: {reader["TotalOrders"]} | ⏳ Pending: {reader["PendingOrders"]} | ✅ Completed: {reader["CompletedOrders"]}";
                    }
                }
            }
        }

        

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form14 f14 = new Form14();
            f14.Show();
            this.Hide();
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            

        }



        //changes the list in data grid view according to the selected combobox item
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedFilter = comboBox3.SelectedItem.ToString();
            LoadOrders(selectedFilter);
        }



        //logout btn
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
        }

        //assign btn
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order to assign.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBox2.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a staff member to assign.", "No Staff Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentStatus = dataGridView1.SelectedRows[0].Cells["Status"].Value.ToString();

            if (currentStatus == "Waiting")
            {
                MessageBox.Show(
                    "This order must be verified first.",
                    "Action not allowed"
                );
                return;
            }

            if (currentStatus == "Declined" || currentStatus == "Completed")
            {
                MessageBox.Show(
                    "This order cannot be assigned.",
                    "Action not allowed"
                );
                return;
            }

            if (currentStatus != "Pending")
            {
                MessageBox.Show(
                    "Only Pending Orders Can be Assigned."
                );
                return;
            }


            int orderId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["OrderId"].Value);
            string staffUsername = comboBox2.SelectedItem.ToString();

            string query = "UPDATE orders SET AssignedStaff = @Staff, Status = 'Assigned' WHERE OrderId = @OrderId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Staff", staffUsername);
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Order #{orderId} assigned to {staffUsername}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadOrders(comboBox1.SelectedItem.ToString());
                        LoadStats();
                    }
                    else
                    {
                        MessageBox.Show("Failed to assign order.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        //approve btn
        private void button2_Click(object sender, EventArgs e)
        {
            string currentStatus = dataGridView1.SelectedRows[0].Cells["Status"].Value.ToString();
            int orderId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["OrderId"].Value);


            if (currentStatus != "Waiting")
            {
                MessageBox.Show(
                    "Only Waiting Orders should be verified."
                );
                return;
            }
            string query = "UPDATE orders SET Status = 'Pending' WHERE OrderId = @OrderId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Status changed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadOrders(comboBox1.SelectedItem.ToString());
                        LoadStats();
                    }
                    else
                    {
                        MessageBox.Show("Failed to Change Status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        //decline btn
        private void button6_Click(object sender, EventArgs e)
        {
            string currentStatus = dataGridView1.SelectedRows[0].Cells["Status"].Value.ToString();
            int orderId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["OrderId"].Value);


            if (currentStatus != "Waiting")
            {
                MessageBox.Show(
                    "Only Waiting Orders Can be Declined."
                );
                return;
            }
            string query = "UPDATE orders SET Status = 'Declined' WHERE OrderId = @OrderId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Status changed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadOrders(comboBox1.SelectedItem.ToString());
                        LoadStats();
                    }
                    else
                    {
                        MessageBox.Show("Failed to Change Status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }













        // ............................ Rental Tab ...........................

        private void LoadRentals(string filterStatus = "All Rentals")
        {
            string query = @"SELECT RentalId, CustomerUsername, Phone, Address, ItemName, Quantity, RentalDate, ReturnDate, RentalCost, DepositAmount, Status, AssignedStaff, CreatedAt 
                    FROM rentals 
                    ORDER BY CreatedAt DESC";

            if (filterStatus != "All Rentals")
            {
                query = @"SELECT RentalId, CustomerUsername, Phone, Address, ItemName, Quantity, RentalDate, ReturnDate, RentalCost, DepositAmount, Status, AssignedStaff, CreatedAt 
                    FROM rentals 
                    WHERE Status = @Status
                    ORDER BY CreatedAt DESC";
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (filterStatus != "All Rentals")
                    {
                        command.Parameters.AddWithValue("@Status", filterStatus);
                    }

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    dataGridView3.DataSource = dataTable;
                }
            }
        }

        private void LoadStaffListForRentals()
        {
            comboBox6.Items.Clear();
            comboBox6.Items.Add("Select Staff");

            string query = "SELECT Username FROM staff";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        comboBox6.Items.Add(reader["Username"].ToString());
                    }
                }
            }

            comboBox6.SelectedIndex = 0;
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedFilter = comboBox5.SelectedItem.ToString();
            LoadRentals(selectedFilter);
        }


        //assign btn
        private void button11_Click(object sender, EventArgs e)
        {
            
            if (dataGridView3.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a rental to assign.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBox6.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a staff member to assign.", "No Staff Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rentalId = Convert.ToInt32(dataGridView3.SelectedRows[0].Cells["RentalId"].Value);
            string staffUsername = comboBox6.SelectedItem.ToString();
            string currStatus = dataGridView3.SelectedRows[0].Cells["status"].Value.ToString().Trim();

            if(currStatus != "Reserved")
            {
                MessageBox.Show("Only Reserved Rentals Can be Assigned.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string query = "UPDATE rentals SET AssignedStaff = @Staff, Status = 'Assigned' WHERE RentalId = @RentalId";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Staff", staffUsername);
                        command.Parameters.AddWithValue("@RentalId", rentalId);

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"Rental #{rentalId} assigned to {staffUsername}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadRentals(comboBox5.SelectedItem.ToString());
                        }
                        else
                        {
                            MessageBox.Show("Failed to assign rental.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }

             
        }


        //cancel btn
        private void button14_Click(object sender, EventArgs e)
        {
            
            if (dataGridView3.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a rental to cancel.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rentalId = Convert.ToInt32(dataGridView3.SelectedRows[0].Cells["RentalId"].Value);
            string currentStatus = dataGridView3.SelectedRows[0].Cells["Status"].Value.ToString().Trim();

            if (currentStatus != "Reserved")
            {
                MessageBox.Show("Only Reserved Rentals Can be Cancelled.", "Cannot Cancel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show($"Are you sure you want to cancel Rental #{rentalId}?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string itemName = dataGridView3.SelectedRows[0].Cells["ItemName"].Value.ToString();

                string updateRental = "UPDATE rentals SET Status = 'Cancelled' WHERE RentalId = @RentalId";
                string updateInventory = "UPDATE rental_inventory SET AvailableQuantity = AvailableQuantity + 1 WHERE ItemName = @ItemName";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(updateRental, connection))
                    {
                        command.Parameters.AddWithValue("@RentalId", rentalId);
                        command.ExecuteNonQuery();
                    }

                    using (SqlCommand command = new SqlCommand(updateInventory, connection))
                    {
                        command.Parameters.AddWithValue("@ItemName", itemName);
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show($"Rental #{rentalId} cancelled. Item returned to inventory.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRentals(comboBox5.SelectedItem.ToString());
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }







    //.................................Manage User..................................
    private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
    {
            

    }
    private void tabPage2_Click(object sender, EventArgs e)
    {

    }

    private void panel8_Paint(object sender, PaintEventArgs e)
    {

    }


    //Load btn
    private void button7_Click(object sender, EventArgs e)
    {
        if (comboBox4.SelectedIndex == 0)
        {
            MessageBox.Show("Select a User", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string selectedUser = comboBox4.SelectedItem.ToString();

        string query = $"SELECT * FROM {selectedUser}";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                DataTable table = new DataTable();
                table.Load(reader);

                dataGridView2.DataSource = table;
            }
        }

    }





    // Update User btn
    private void button9_Click(object sender, EventArgs e)
    {
        if (comboBox4.SelectedIndex == 0)
        {
            MessageBox.Show("Select a User Type first.");
            return;
        }

        if (dataGridView2.SelectedRows.Count == 0)
        {
            MessageBox.Show("Select a user to update.");
            return;
        }

        string userType = comboBox4.SelectedItem.ToString();

        if(userType == "Customer")
        {
            DataGridViewRow row = dataGridView2.SelectedRows[0];
            Form11 f11 = new Form11(userType, row.Cells["Name"].Value.ToString(), row.Cells["Username"].Value.ToString(), row.Cells["Phone"].Value.ToString(), row.Cells["Address"].Value.ToString(), row.Cells["Password"].Value.ToString(), row.Cells["SecurityAnswer"].Value.ToString());
            f11.Show();
        }
        else if(userType == "Staff")
        {
            
            DataGridViewRow row = dataGridView2.SelectedRows[0];

            Form12 f12 = new Form12(userType, row.Cells["Username"].Value.ToString(), row.Cells["Password"].Value.ToString());
            f12.Show();
        }


        button7_Click(null, null);
    }


        
    // delete btn
    private void button8_Click(object sender, EventArgs e)
    {
        if (dataGridView2.SelectedRows.Count == 0)
        {
            MessageBox.Show("Select a user to delete.");
            return;
        }

        if (comboBox4.SelectedIndex == 0)
        {
            MessageBox.Show("Select user type.");
            return;
        }

        string username = dataGridView2.SelectedRows[0].Cells["Username"].Value.ToString();
        string selectedUser = comboBox4.SelectedItem.ToString();

        DialogResult result = MessageBox.Show(
            "Are you sure you want to delete this user?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );

        if (result != DialogResult.Yes)
            return;

        string tableName = "";

        if (selectedUser == "Customer")
            tableName = "customer";
        else if (selectedUser == "Staff")
            tableName = "staff";

        string query = $"DELETE FROM {tableName} WHERE Username = @username";

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@username", username);

                con.Open();
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    MessageBox.Show("User deleted successfully.");
                else
                    MessageBox.Show("Delete failed.");
            }
        }


        // refresh grid
        button7_Click(null, null);
    }

        
    }
}
