using DAL;
using System.Collections.Generic;

namespace BLL
{
    public class ProductService
    {
        private readonly ProductRepository _repo = new ProductRepository();

        public List<Product> GetAllProducts()
        {
            return _repo.GetAll();
        }
        public Product GetProductById(int id)
        {
            return _repo.GetById(id);
        }
        public void AddProduct(Product product)
        {
            _repo.Add(product);
        }

        public void UpdateProduct(Product product)
        {
            _repo.Update(product);
        }

        public void DeleteProduct(int id)
        {
            _repo.Delete(id);
        }
    }
}
