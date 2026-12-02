using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SmartLaundry
{
    public partial class Form5 : Form
    {
        private readonly string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";

        private string loggedInUsername;


        decimal totalPrice = 0;
        public Form5(string username = "")
        {
            InitializeComponent();
            loggedInUsername = username;
        }


        private void Form5_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Bedsheet (৳50)");
            comboBox1.Items.Add("Blanket (৳80)");
            comboBox1.Items.Add("Jeans (৳35)");
            comboBox1.Items.Add("Shirt (৳30)");
            comboBox1.Items.Add("Pants (৳30)");
            comboBox1.Items.Add("T-shirt (৳20)");
            comboBox1.Items.Add("Undergarments (৳15)");

            comboBox2.Items.Add("Normal Wash");
            comboBox2.Items.Add("Dry Wash");

            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void labelTitle_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cloth = comboBox1.Text.Split('(')[0].Trim();
            string wash = comboBox2.Text;
            int qty = (int)numericUpDown1.Value;
            bool iron = checkBox1.Checked;

            if (qty <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0");
                return;
            }

            decimal price = 0;

            if (cloth == "Bedsheet") price = 50;
            else if (cloth == "Blanket") price = 80;
            else if (cloth == "Jeans") price = 35;
            else if (cloth == "Shirt") price = 30;
            else if (cloth == "Pants") price = 30;
            else if (cloth == "T-shirt") price = 20;
            else if (cloth == "Undergarments") price = 15;

            if (wash == "Dry Wash")
                price += 10;

            if (iron)
                price += 10;

            


            if (listbox1.Items.Count == 1 && listbox1.Items[0].ToString() == "No items selected")
            {
                listbox1.Items.Clear();
            }

            string newItem = cloth + " x" + qty + " (" + wash + (iron ? " + Iron" : "") + ")";
            //checking if the items is duplicate
            foreach (var item in listbox1.Items)
            {
                if (item.ToString() == newItem)
                {
                    MessageBox.Show("This item is already added.");
                    return;
                }
            }


            listbox1.Items.Add(newItem);

            decimal itemTotal = price * qty;
            totalPrice += itemTotal;



            label6.Text = "৳ " + totalPrice;

            // reset inputs
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            numericUpDown1.Value = 0;
            checkBox1.Checked = false;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        //fuction to save order in database
        private void InsertOrder(string paymentMethod, string status, string txnId, string items)
        {
            string phone = "";
            string address = "";

            // Fetching phone & address
            string fetchQuery = "SELECT Phone, Address FROM customer WHERE Username = @username";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(fetchQuery, con))
                {
                    cmd.Parameters.AddWithValue("@username", loggedInUsername);
                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        phone = reader["Phone"].ToString();
                        address = reader["Address"].ToString();
                    }
                    reader.Close();
                }
            }

            // Insert order
            string insertQuery = @"INSERT INTO orders
                                (CustomerUsername, Phone, Address, Items, PickupDate, PaymentMethod, TotalPrice, Status, CreatedAt)
                                VALUES
                                (@User, @Phone, @Address, @Items, @Pickup, @Pay, @Total, @Status, @Time)";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.Parameters.AddWithValue("@User", loggedInUsername);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@Items", items);
                    cmd.Parameters.AddWithValue("@Pickup", datePickup.Value.Date);
                    cmd.Parameters.AddWithValue("@Pay", paymentMethod);
                    cmd.Parameters.AddWithValue("@Total", totalPrice);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Time", DateTime.Now);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }



        private void button2_Click(object sender, EventArgs e)
        {
            if (listbox1.Items.Count == 0 ||
            (listbox1.Items.Count == 1 && listbox1.Items[0].ToString() == "No items selected"))
            {
                MessageBox.Show("Please add at least one item.");
                return;
            }

            //merge the big string
            string items = "";
            foreach (var item in listbox1.Items)
                items += item + ", ";
            items = items.Substring(0, items.Length - 2);

            if (radioButton1.Checked) 
            {
                
                InsertOrder("Cash on Delivery", "Pending", "", items);

                MessageBox.Show("Order placed successfully!");
                this.Hide();
                new Form3(loggedInUsername).Show();
            }
            else 
            {
                

                Form8 f8 = new Form8(loggedInUsername, items, totalPrice, datePickup.Value.Date);
                f8.Show();
                this.Hide();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3(loggedInUsername);
            f3.Show();
            this.Hide();

        }
    }
}
