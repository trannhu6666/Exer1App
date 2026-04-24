using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using BLL;
using DAL;
namespace WinformUI
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerService _customerService;
        public CustomerForm()
        {
            InitializeComponent();
            _customerService = new CustomerService();
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            var customer = new Customer
            {
                Name = txtName.Text,
                Email = txtEmail.Text
            };
            _customerService.AddCustomer(customer);
            LoadCustomers();
            MessageBox.Show("Customer added successfully!");
        }
         private void btnUpdate_Click(object sender, EventArgs e)
         {
            int customerId = int.Parse(txtCustomerId.Text);

            var customer = new Customer
            {
                Id = customerId,
                Name = txtName.Text,
                Email = txtEmail.Text
            };

            _customerService.UpdateCustomer(customer);
            LoadCustomers();
            MessageBox.Show("Customer updated successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int customerId = int.Parse(txtCustomerId.Text);

            _customerService.DeleteCustomer(customerId);
            LoadCustomers();
            MessageBox.Show("Customer deleted successfully!");
        }
        private void LoadCustomers()
        {
            var customers = _customerService.GetAllCustomers();
            dataGridViewCustomer.DataSource = customers;
        }

        private void CustomerForm_Load_1(object sender, EventArgs e)
        {
            LoadCustomers();

        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            int customerId = int.Parse(txtCustomerId.Text);
            var customer = _customerService.GetCustomer(customerId);
            if (customer != null)
            {
                txtName.Text = customer.Name;
                txtEmail.Text = customer.Email;
            }
            else
            {
                MessageBox.Show("Customer not found!");
            }
        }
    }
}
