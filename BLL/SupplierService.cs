using DAL;
using System.Collections.Generic;

namespace BLL
{
    public class SupplierService
    {
        private readonly SupplierRepository _repo = new SupplierRepository();

        public List<Supplier> GetAllSuppliers()
        {
            return _repo.GetAll();
        }

        public Supplier GetSupplierById(int id)
        {
            return _repo.GetById(id);
        }

        public void AddSupplier(Supplier supplier)
        {
            _repo.Add(supplier);
        }

        public void UpdateSupplier(Supplier supplier)
        {
            _repo.Update(supplier);
        }

        public void DeleteSupplier(int id)
        {
            _repo.Delete(id);
        }
    }
}
