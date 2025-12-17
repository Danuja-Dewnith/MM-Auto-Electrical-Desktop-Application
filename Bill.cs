using MMelectrical;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MMelectrical
{
    public partial class Bill : Form
    {
        private string connectionString = "Data Source=DESKTOP-O2J2PBF;Initial Catalog=MMelectrical;Integrated Security=True;TrustServerCertificate=True";

        public Bill()
        {
           
            InitializeComponent();
            // Define the size of the form
            this.Size = new Size(1348, 913);
           

            // Attach event handlers
            textBox2.TextChanged += textBox2_TextChanged;
            textBox4.TextChanged += textBox4_TextChanged;
        }

        private void Bill_Load(object sender, EventArgs e)
        {
            // Optional initialization logic

            if (dataGridView1.Columns.Count == 0) // Check if columns are already added
            {
                dataGridView1.Columns.Add("ItemId", "Item ID");
                dataGridView1.Columns.Add("ItemName", "Item Name");
                dataGridView1.Columns.Add("Quantity", "Quantity");
                dataGridView1.Columns.Add("Price", "Price");
                dataGridView1.Columns.Add("Total", "Total");
            }

            // Define columns for dataGridView2 (services DataGridView)
            if (dataGridView2.Columns.Count == 0) // Check if columns are already added
            {
                dataGridView2.Columns.Add("ServiceId", "Service ID");
                dataGridView2.Columns.Add("ServiceName", "Service Name");
                dataGridView2.Columns.Add("Description", "Description");
                dataGridView2.Columns.Add("Price", "Price");
                dataGridView2.Columns.Add("Total", "Total");
            }
        }

        private void iadd_Click(object sender, EventArgs e)
        {
            // Get item details
            string itemId = textBox2.Text;
            string itemName = textBox9.Text;
            int quantity = int.TryParse(textBox3.Text, out int qty) ? qty : 0;
            decimal price = decimal.TryParse(textBox6.Text, out decimal itemPrice) ? itemPrice : 0;

            if (string.IsNullOrEmpty(itemId) || string.IsNullOrEmpty(itemName) || quantity <= 0 || price <= 0)
            {
                MessageBox.Show("Please enter valid item details.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Calculate total
            decimal total = quantity * price;
            textBox5.Text = total.ToString();

            // Add to DataGridView
            dataGridView1.Rows.Add(itemId, itemName, quantity, price, total);

            // Clear input fields after adding
            ClearItemInputs();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string itemId = textBox2.Text;

            if (!string.IsNullOrEmpty(itemId))
            {
                FetchItemDetails(itemId);
            }
            else
            {
                // Clear the fields if item ID is empty
                textBox9.Text = string.Empty; // Item Name
                textBox6.Text = string.Empty; // Price
                textBox3.Text = string.Empty;
            }
        }

        private void FetchItemDetails(string itemId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT Item_Name, Unit_Price FROM Items WHERE Item_ID = @ItemID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ItemID", itemId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                textBox9.Text = reader["Item_Name"].ToString(); // Populate item name
                                textBox6.Text = reader["Unit_Price"].ToString();   // Populate price
                            }
                            else
                            {
                                // Clear the fields if item not found
                                textBox9.Text = string.Empty;
                                textBox6.Text = string.Empty;
                                textBox3.Text = string.Empty;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while fetching item details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Get service details
            string serviceId = textBox4.Text;
            string serviceName = textBox10.Text;
            string description = textBox7.Text;
            decimal price = decimal.TryParse(textBox11.Text, out decimal servicePrice) ? servicePrice : 0;

            if (string.IsNullOrEmpty(serviceId) || string.IsNullOrEmpty(serviceName) || price <= 0)
            {
                MessageBox.Show("Please enter valid service details.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Add to DataGridView
            dataGridView2.Rows.Add(serviceId, serviceName, description, price, price);

            // Clear input fields after adding
            ClearServiceInputs();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            string serviceId = textBox4.Text;

            if (!string.IsNullOrEmpty(serviceId))
            {
                FetchServiceDetails(serviceId);
            }
            else
            {
                // Clear the fields if service ID is empty
                textBox10.Text = string.Empty; // Service Name
                textBox11.Text = string.Empty; // Price
                textBox7.Text = string.Empty;  // Description
            }
        }

        private void FetchServiceDetails(string serviceId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT Service_Name, Price FROM Service WHERE Service_ID = @ServiceID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ServiceID", serviceId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                textBox10.Text = reader["Service_Name"].ToString(); // Populate service name
                                textBox11.Text = reader["Price"].ToString();       // Populate price
                            }
                            else
                            {
                                // Clear the fields if service not found
                                textBox10.Text = string.Empty;
                                textBox11.Text = string.Empty;
                                textBox7.Text = string.Empty;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while fetching service details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearItemInputs()
        {
            textBox2.Clear(); // Item ID
            textBox9.Clear(); // Item Name
            textBox3.Clear(); // Quantity
            textBox6.Clear(); // Price
        }

        private void ClearServiceInputs()
        {
            textBox4.Clear(); // Service ID
            textBox10.Clear(); // Service Name
            textBox7.Clear(); // Description
            textBox11.Clear(); // Price
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            this.Close();
            Bill bill = new Bill();
            bill.Show();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            this.Close();
            Customer customer = new Customer();
            customer.Show();
        }

        private void bservice_Click(object sender, EventArgs e)
        {
            this.Close();
            Service service = new Service();
            service.Show();
        }

        private void bitem_Click(object sender, EventArgs e)
        {
            this.Close();
            Item item = new Item();
            item.Show();
        }

        private void bhome_Click(object sender, EventArgs e)
        {
            this.Close();
            Home home = new Home();
            home.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Get customer details
            string customerId = textBox12.Text;
            string customerName = textBox1.Text;

            if (string.IsNullOrEmpty(customerId) || string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Please enter valid customer details.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Calculate the subtotal for items and services
            decimal itemSubtotal = 0;
            decimal serviceSubtotal = 0;

            // Save items and calculate their subtotal
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Total"]?.Value != null)
                {
                    decimal itemTotal = Convert.ToDecimal(row.Cells["Total"].Value);
                    itemSubtotal += itemTotal;

                    // Save item to the database
                    string itemId = row.Cells["ItemId"]?.Value.ToString();
                    string itemName = row.Cells["ItemName"]?.Value.ToString();
                    int quantity = Convert.ToInt32(row.Cells["Quantity"]?.Value);
                    decimal price = Convert.ToDecimal(row.Cells["Price"]?.Value);

                    SaveToDatabase(itemId, itemName, quantity, price, itemTotal, "Item", customerId, customerName, itemSubtotal);
                }
            }

            // Save services and calculate their subtotal
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["Total"]?.Value != null)
                {
                    decimal serviceTotal = Convert.ToDecimal(row.Cells["Total"].Value);
                    serviceSubtotal += serviceTotal;

                    // Save service to the database
                    string serviceId = row.Cells["ServiceId"]?.Value.ToString();
                    string serviceName = row.Cells["ServiceName"]?.Value.ToString();
                    string description = row.Cells["Description"]?.Value.ToString();
                    decimal servicePrice = Convert.ToDecimal(row.Cells["Price"]?.Value);

                    SaveToDatabase(serviceId, serviceName, 0, servicePrice, serviceTotal, "Service", customerId, customerName, serviceSubtotal);
                }
            }

            // Calculate the grand total
            decimal grandTotal = itemSubtotal + serviceSubtotal;

            // Display the grand total in a textbox (textBoxSubTotal)
            textBox8.Text = grandTotal.ToString("C2");

            MessageBox.Show("Order saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveToDatabase(string id, string name, int quantity, decimal price, decimal total, string type, string customerId, string customerName, decimal subTotal)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Insert both items and services into the same table, differentiated by the 'Type' column
                    string query = "INSERT INTO Orders (ID, Name, Quantity, Price, Total, Type, Customer_ID, Customer_Name, Sub_Total, Date) " +
                                   "VALUES (@ID, @Name, @Quantity, @Price, @Total, @Type, @CustomerID, @CustomerName, @SubTotal, @Date)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", id);
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Quantity", quantity);
                        command.Parameters.AddWithValue("@Price", price);
                        command.Parameters.AddWithValue("@Total", total);
                        command.Parameters.AddWithValue("@Type", type); // "Item" or "Service"
                        command.Parameters.AddWithValue("@CustomerID", customerId);
                        command.Parameters.AddWithValue("@CustomerName", customerName);
                        command.Parameters.AddWithValue("@SubTotal", subTotal); // Add SubTotal as a parameter
                        command.Parameters.AddWithValue("@Date", DateTime.Now); // Add current date and time

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving to the database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pay_Click(object sender, EventArgs e)
        {
            // Assuming customerId or orderId is available as an identifier
            string customerId = textBox12.Text; // or use order ID if applicable

            // Check if customer ID is provided
            if (string.IsNullOrEmpty(customerId))
            {
                MessageBox.Show("Please select a valid order or customer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Update status to "Paid" for the corresponding order
            UpdateOrderStatusToPaid(customerId);
        }

        private void UpdateOrderStatusToPaid(string customerId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Query to update the order status to "Paid"
                    string query = "UPDATE Order_Sum SET Status = @Status WHERE Custtomer_ID = @CustomerID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Status", "Paid");
                        command.Parameters.AddWithValue("@CustomerID", customerId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Payment processed successfully and status updated to 'Paid'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Optionally, refresh the data in the grid to reflect the updated status
                            LoadOrderSummary();
                        }
                        else
                        {
                            MessageBox.Show("No order found for the specified customer ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while processing the payment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            // Capture customer ID and name
            string customerId = textBox12.Text; // Assuming textBox12 holds the customer ID
            string customerName = textBox1.Text; // Assuming textBox1 holds the customer name

            // Check if the customer details are valid
            if (string.IsNullOrEmpty(customerId) || string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Please enter valid customer details.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Calculate subtotal for items and services
            decimal itemSubtotal = 0;
            decimal serviceSubtotal = 0;

            // Calculate item subtotal
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Total"]?.Value != null)
                {
                    decimal itemTotal = Convert.ToDecimal(row.Cells["Total"].Value);
                    itemSubtotal += itemTotal;
                }
            }

            // Calculate service subtotal
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["Total"]?.Value != null)
                {
                    decimal serviceTotal = Convert.ToDecimal(row.Cells["Total"].Value);
                    serviceSubtotal += serviceTotal;
                }
            }

            // Calculate the grand total (itemSubtotal + serviceSubtotal)
            decimal grandTotal = itemSubtotal + serviceSubtotal;

            // Set the default status as "Not Paid"
            string status = "Not Paid"; // Status is now set to "Not Paid"

            // Get the current date and time
            DateTime orderDate = DateTime.Now;

            // Save the customer details, date, status, and subtotal in the 'order_sum' table
            SaveOrderSummary(customerId, customerName, orderDate, status, grandTotal);

            // Load the order summary data into dataGridView3
            LoadOrderSummary();
        }

        private void SaveOrderSummary(string customerId, string customerName, DateTime orderDate, string status, decimal subtotal)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Insert data into the order_sum table
                    string query = "INSERT INTO Order_Sum (Custtomer_ID, Custtomer_Name, Date, Status, Sub_Total) " +
                                   "VALUES (@CustomerID, @CustomerName, @OrderDate, @Status, @SubTotal)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CustomerID", customerId);
                        command.Parameters.AddWithValue("@CustomerName", customerName);
                        command.Parameters.AddWithValue("@OrderDate", orderDate);
                        command.Parameters.AddWithValue("@Status", status); // "Not Paid"
                        command.Parameters.AddWithValue("@SubTotal", subtotal);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Order summary saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving the order summary: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrderSummary()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Query to fetch all order summaries
                    string query = "SELECT Custtomer_ID, Custtomer_Name, Date, Status, Sub_Total FROM Order_Sum";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter dataAdapter = new SqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            dataAdapter.Fill(dataTable);

                            // Bind data to dataGridView3
                            dataGridView3.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading the order summary: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Formbill reportViewerForm = new Formbill();
            reportViewerForm.Show();

        }
    }
}
