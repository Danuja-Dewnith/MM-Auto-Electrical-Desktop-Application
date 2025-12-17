using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MMelectrical
{
    public partial class Customer : Form
    {
        private readonly string connectionString = "Data Source=DESKTOP-O2J2PBF;Initial Catalog=MMelectrical;Integrated Security=True";

        public Customer()
        {
            InitializeComponent();
            this.Size = new Size(1348, 913);
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void button6_Click(object sender, EventArgs e) // Add Button
        {
            if (!ValidateInput(out string errorMessage))
            {
                MessageBox.Show(errorMessage);
                return;
            }

            string query = "INSERT INTO Custtomer (Custtomer_Name, Email, Address, Contact_No, Lane_No) VALUES (@name, @category, @address, @contact, @lane)";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@name", textBox1.Text),
                new SqlParameter("@category", textBox4.Text),
                new SqlParameter("@address", textBox2.Text),
                new SqlParameter("@contact", textBox3.Text),
                new SqlParameter("@lane", textBox5.Text)
            };

            ExecuteQuery(query, parameters);
            MessageBox.Show("Item Added Successfully");
            LoadItems();
            ClearFields();
        }

        private void log_Click(object sender, EventArgs e) // Update Button
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to edit.");
                return;
            }

            if (!ValidateInput(out string errorMessage))
            {
                MessageBox.Show(errorMessage);
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Custtomer_ID"].Value);
            string query = "UPDATE Custtomer SET Custtomer_Name=@name, Email=@category, Address=@address, Contact_No=@contact, Lane_No=@lane WHERE Custtomer_ID=@id";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@id", id),
                new SqlParameter("@name", textBox1.Text),
                new SqlParameter("@category", textBox4.Text),
                new SqlParameter("@address", textBox2.Text),
                new SqlParameter("@contact", textBox3.Text),
                new SqlParameter("@lane", textBox5.Text)
            };

            ExecuteQuery(query, parameters);
            MessageBox.Show("Item Updated Successfully");
            LoadItems();
            ClearFields();
        }

        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrEmpty(textBox1.Text))
            {
                errorMessage = "Name is required.";
                return false;
            }
            if (string.IsNullOrEmpty(textBox4.Text))
            {
                errorMessage = "Email is required.";
                return false;
            }
            if (string.IsNullOrEmpty(textBox2.Text))
            {
                errorMessage = "Address is required.";
                return false;
            }
            if (string.IsNullOrEmpty(textBox3.Text))
            {
                errorMessage = "Valid contact number is required.";
                return false;
            }
            if (string.IsNullOrEmpty(textBox5.Text))
            {
                errorMessage = "Lane number is required.";
                return false;
            }

            return true;
        }

        private void ExecuteQuery(string query, List<SqlParameter> parameters)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database operation failed: " + ex.Message);
                }
            }
        }

        private void LoadItems()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT Custtomer_ID, Custtomer_Name, Email, Address, Contact_No, Lane_No FROM Custtomer";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading items: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].Cells[0].Value != null)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    textBox1.Text = row.Cells["Custtomer_Name"].Value?.ToString();
                    textBox4.Text = row.Cells["Email"].Value?.ToString();
                    textBox2.Text = row.Cells["Address"].Value?.ToString();
                    textBox3.Text = row.Cells["Contact_No"].Value?.ToString();
                    textBox5.Text = row.Cells["Lane_No"].Value?.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving row data: " + ex.Message);
            }
        }

        private void button7_Click(object sender, EventArgs e) // Delete Button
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
                    string query = "DELETE FROM Custtomer WHERE Custtomer_ID=@id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Custtomer_ID"].Value));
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

        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Close();
            Home home = new Home();
            home.Show();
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

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            Customer customer = new Customer();
            customer.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
            Bill bill = new Bill();
            bill.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Formcustomer reportViewerForm = new Formcustomer();
            reportViewerForm.Show();
        }
    }
}