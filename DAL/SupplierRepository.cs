using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SupplierRepository
    {
        private readonly Exer1DbContext _context = new Exer1DbContext();

        public List<Supplier> GetAll()
        {
            return _context.Suppliers.ToList();
        }

        public void Add(Supplier supplier)
        {
            _context.Suppliers.Add(supplier);
            _context.SaveChanges();
        }
        public Supplier GetById(int id)
        {
            return _context.Suppliers.FirstOrDefault(s => s.SupplierID == id);
        }
        public void Update(Supplier supplier)
        {
            var s = _context.Suppliers.Find(supplier.SupplierID);
            if (s != null)
            {
                s.SupplierName = supplier.SupplierName;
                s.Email = supplier.Email;
                s.Phone = supplier.Phone;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var s = _context.Suppliers.Find(id);
            if (s != null)
            {
                _context.Suppliers.Remove(s);
                _context.SaveChanges();
            }
        }
    }
}
