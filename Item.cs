using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MMelectrical
{
    public partial class Item : Form
    {
        private readonly string connectionString = "Data Source=DESKTOP-O2J2PBF;Initial Catalog=MMelectrical;Integrated Security=True";

        public Item()
        {
            InitializeComponent();
            // Define the size of the form
            this.Size = new Size(1348, 913);
            LoadItems();
        }

        // Load Items into DataGridView
        private void LoadItems()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT Item_ID, Item_Name, Category, Unit_Price, Quantity, Taken_Price FROM Items";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.AutoGenerateColumns = true;
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading items: " + ex.Message);
                }
            }
        }

        // Clear Input Fields
        private void ClearFields()
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }

        // Add Item
        private void add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || comboBox1.SelectedIndex == -1 ||
                !float.TryParse(textBox2.Text, out float price) || !int.TryParse(textBox3.Text, out int quantity) ||
                !float.TryParse(textBox4.Text, out float priceTaken))
            {
                MessageBox.Show("Please fill all fields with valid data.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "INSERT INTO Items (Item_Name, Category, Unit_Price, Quantity, Taken_Price) VALUES (@name, @category, @price, @quantity, @priceTaken)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", textBox1.Text);
                        cmd.Parameters.AddWithValue("@category", comboBox1.Text);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@quantity", quantity);
                        cmd.Parameters.AddWithValue("@priceTaken", priceTaken);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Item Added Successfully");
                    LoadItems();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding item: " + ex.Message);
                }
            }
        }

        // Edit Item
        private void edit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to edit.");
                return;
            }

            if (string.IsNullOrEmpty(textBox1.Text) || comboBox1.SelectedIndex == -1 ||
                !decimal.TryParse(textBox2.Text, out decimal price) || !int.TryParse(textBox3.Text, out int quantity) ||
                !decimal.TryParse(textBox4.Text, out decimal priceTaken))
            {
                MessageBox.Show("Please fill all fields with valid data.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "UPDATE Items SET Item_Name=@name, Category=@category, Unit_Price=@price, Quantity=@quantity, Taken_Price=@priceTaken WHERE item_id=@id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value));
                        cmd.Parameters.AddWithValue("@name", textBox1.Text);
                        cmd.Parameters.AddWithValue("@category", comboBox1.Text);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@quantity", quantity);
                        cmd.Parameters.AddWithValue("@priceTaken", priceTaken);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Item Updated Successfully");
                    LoadItems();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating item: " + ex.Message);
                }
            }
        }

        // Delete Item
        private void delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to delete.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "DELETE FROM Items WHERE Item_Id=@id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value));
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Item Deleted Successfully");
                    LoadItems();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting item: " + ex.Message);
                }
            }
        }

        // Populate fields when a row is clicked
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure that a valid row (not the header) is clicked
            if (e.RowIndex >= 0)  // Check if the clicked row is not the header
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Load data from the selected row into the textboxes and combobox
                textBox1.Text = row.Cells["Item_Name"].Value?.ToString();
                comboBox1.Text = row.Cells["Category"].Value?.ToString();
                textBox2.Text = row.Cells["Unit_Price"].Value?.ToString();
                textBox3.Text = row.Cells["Quantity"].Value?.ToString();
                textBox4.Text = row.Cells["Taken_Price"].Value?.ToString();
            }
        }

        // Navigation buttons (Home, Customer, Service, Bill)
        private void button9_Click(object sender, EventArgs e)
        {
            this.Close();
            Home home = new Home();
            home.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            Customer customer = new Customer();
            customer.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            Item item = new Item();
            item.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            Service service = new Service();
            service.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
            Bill bill = new Bill();
            bill.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Label1 clicked!");
        }

        // Search functionality for the Button click event
        private void search_Click(object sender, EventArgs e)
        {
            string searchTerm = textBox5.Text.Trim(); // Get the text from the search textbox

            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Please enter a search term.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Query to search by Item_Name or Category or any other column as needed
                    string query = "SELECT Item_ID, Item_Name, Category, Unit_Price, Quantity, Taken_Price FROM Items WHERE Item_ID  LIKE @searchTerm";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Add parameters to prevent SQL injection
                        cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Bind the results to the DataGridView
                        dataGridView1.DataSource = dt;

                        // If results are found, populate the first row's data in the textboxes
                        if (dataGridView1.Rows.Count > 0)
                        {
                            DataGridViewRow row = dataGridView1.Rows[0]; // Take the first row (or you can change this logic based on user needs)

                            textBox1.Text = row.Cells["Item_Name"].Value?.ToString();
                            comboBox1.Text = row.Cells["Category"].Value?.ToString();
                            textBox2.Text = row.Cells["Unit_Price"].Value?.ToString();
                            textBox3.Text = row.Cells["Quantity"].Value?.ToString();
                            textBox4.Text = row.Cells["Taken_Price"].Value?.ToString();
                        }
                        else
                        {
                            MessageBox.Show("No items found matching the search criteria.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching items: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            CrystalReportViewerForm reportViewerForm = new CrystalReportViewerForm();
            reportViewerForm.Show();
        }
    }
}
