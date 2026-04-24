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
    public partial class ProductForm : Form
    {
        private readonly ProductService _service;

        public ProductForm()
        {
            InitializeComponent();
            _service = new ProductService();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var product = new Product
            {
                ProductName = txtName.Text,
                Price = double.Parse(txtPrice.Text),
                SupplierID = int.Parse(txtSupplierID.Text)
            };

            _service.AddProduct(product);
            LoadProducts();
            MessageBox.Show("Product added successfully!");
        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtProductID.Text);
            var product = _service.GetProductById(id);

            if (product != null)
            {
                txtName.Text = product.ProductName;
                txtPrice.Text = product.Price.ToString();
                txtSupplierID.Text = product.SupplierID.ToString();
            }
            else
            {
                MessageBox.Show("Product not found!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var product = new Product
            {
                ProductID = int.Parse(txtProductID.Text),
                ProductName = txtName.Text,
                Price = double.Parse(txtPrice.Text),
                SupplierID = int.Parse(txtSupplierID.Text)
            };

            _service.UpdateProduct(product);
            LoadProducts();
            MessageBox.Show("Product updated successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var product = new Product
            {
                ProductID = int.Parse(txtProductID.Text),
                ProductName = txtName.Text,
                Price = double.Parse(txtPrice.Text),
                SupplierID = int.Parse(txtSupplierID.Text)
            };

            _service.UpdateProduct(product);
            LoadProducts();
            MessageBox.Show("Product updated successfully!");
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }
        private void LoadProducts()
        {
            dataGridViewProduct.DataSource = _service.GetAllProducts();
        }
    }
}
