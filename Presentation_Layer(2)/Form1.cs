using System;
using System.Windows.Forms;
using BusinessLayer;

namespace Presentation_Layer_2_
{
    public partial class Form1 : Form
    {
        private string connectionString = "Server=PUTER\\SQLEXPRESS;Database=Northwind;Trusted_Connection=True;";
        private CustomerService _customerService;

        public Form1()
        {
            InitializeComponent();
            _customerService = new CustomerService(connectionString);
        }

        // Handles "Get Customer Count" button click
        private void GetCustomerCount_Click(object sender, EventArgs e)
        {
            try
            {
                int count = _customerService.GetCustomerCount();
                lblCustomerCount.Text = $"Number of customers: {count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving customer count: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Handles "Get Customer Names" button click
        private void GetCustomerNames_Click(object sender, EventArgs e)
        {
            try
            {
                var names = _customerService.GetCustomerNames();
                lstCustomerNames.Items.Clear();

                foreach (var name in names)
                {
                    lstCustomerNames.Items.Add(name);
                }

                if (names.Count == 0)
                {
                    MessageBox.Show("No customers found.", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving customer names: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}




