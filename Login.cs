using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MMelectrical
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            // Define the size of the form (e.g., 800x600 pixels)
            

            // Optional: Center the form on the screen
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Dummy username and password for example
            string username = tusername.Text;
            string password = tpassword.Text;

            // Replace this with actual validation logic
            if (username == "admin" && password == "123")
            {
                // Hide the login form
                this.Hide();

                // Open the new form
                Home home = new Home();
                home.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tusername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
