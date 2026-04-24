using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace DAL
{
    public class ProductRepository
    {
        private readonly Exer1DbContext _context = new Exer1DbContext();

        public List<Product> GetAll()
        {
            return _context.Products.Include(p => p.Supplier).ToList();
        }
        public Product GetById(int id)
        {
            return _context.Products.FirstOrDefault(p => p.ProductID == id);
        }
        public void Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void Update(Product product)
        {
            var p = _context.Products.Find(product.ProductID);
            if (p != null)
            {
                p.ProductName = product.ProductName;
                p.Price = product.Price;
                p.SupplierID = product.SupplierID;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var p = _context.Products.Find(id);
            if (p != null)
            {
                _context.Products.Remove(p);
                _context.SaveChanges();
            }
        }
    }
}
