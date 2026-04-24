using BLL;
using DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormUI
{
    public partial class SupplierForm : Form
    {
        private readonly SupplierService _service;
        public SupplierForm()
        {
            InitializeComponent();
            _service = new SupplierService();
        }

        private void btnAddSuppiler_Click(object sender, EventArgs e)
        {
            var supplier = new Supplier
            {
                SupplierName = txtName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text
            };

            _service.AddSupplier(supplier);
            LoadSuppliers();
            MessageBox.Show("Supplier added successfully!");

        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtSupplierID.Text);
            var supplier = _service.GetSupplierById(id);

            if (supplier != null)
            {
                txtName.Text = supplier.SupplierName;
                txtEmail.Text = supplier.Email;
                txtPhone.Text = supplier.Phone;
            }
            else
            {
                MessageBox.Show("Supplier not found!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var supplier = new Supplier
            {
                SupplierID = int.Parse(txtSupplierID.Text),
                SupplierName = txtName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text
            };

            _service.UpdateSupplier(supplier);
            LoadSuppliers();
            MessageBox.Show("Supplier updated successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtSupplierID.Text);
            _service.DeleteSupplier(id);
            LoadSuppliers();
            MessageBox.Show("Supplier deleted successfully!");
        }
        private void LoadSuppliers()
        {
            dataGridViewSupplier.DataSource = _service.GetAllSuppliers();
        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }
    }
}
