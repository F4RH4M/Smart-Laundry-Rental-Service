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
    public partial class Form8 : Form
    {
        string username;
        string items;
        decimal amount;
        DateTime pickupDate;
        string connectionString = "data source=ACER-NITRO-5\\SQLEXPRESS; database=LS; integrated security=SSPI";

        public decimal Amount { get; set; }

        public Form8(string user, string itemsList, decimal total, DateTime pickup)
        {
            InitializeComponent();

            username = user;
            items = itemsList;
            amount = total;
            pickupDate = pickup;

            label6.Text += " ৳" + amount;

            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string accountNumber = textBox1.Text.Trim();   // bKash / Nagad number
            string txnId = textBox2.Text.Trim();           // Transaction ID

            if (string.IsNullOrEmpty(accountNumber) || string.IsNullOrEmpty(txnId))
            {
                MessageBox.Show("Please enter Account Number and Transaction ID.");
                return;
            }

            if (accountNumber.Length != 11)
            {
                MessageBox.Show("Account number must be 11 digits.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO orders
                                (CustomerUsername, Items, PickupDate, PaymentMethod, TotalPrice, Status, TransactionId, PaymentAccount, CreatedAt)
                                VALUES
                                (@User, @Items, @Pickup, @Pay, @Total, @Status, @Txn, @Account, @Time)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@User", username);
                    cmd.Parameters.AddWithValue("@Items", items);
                    cmd.Parameters.AddWithValue("@Pickup", pickupDate);
                    cmd.Parameters.AddWithValue("@Pay", "Online Payment");
                    cmd.Parameters.AddWithValue("@Total", amount);
                    cmd.Parameters.AddWithValue("@Status", "Waiting"); // 👈 IMPORTANT
                    cmd.Parameters.AddWithValue("@Txn", txnId);
                    cmd.Parameters.AddWithValue("@Account", accountNumber);
                    cmd.Parameters.AddWithValue("@Time", DateTime.Now);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Payment submitted successfully!\nYour order is waiting for admin verification.");
    

            this.Hide();
            Form3 f3 = new Form3(username);
            f3.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form5 f5 = new Form5(username);
            f5.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Form8_Load(object sender, EventArgs e)
        {
            
            comboBox1.SelectedIndex = 1;
        }
    }
}
