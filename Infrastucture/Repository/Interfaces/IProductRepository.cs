using Products1.Infrastucture.Data.Model;
using System.Threading.Tasks;

namespace Products1.Infrastucture.Repository.Interfaces
{
    public interface IProductRepository
    {
        public Task<int> AddProduct(Product product);

        public Task<int> UpdateProduct(Product product);

        public Task<int> DeleteProduct(Product product);

        public Task<Product?> GetProductById(int id);

        public Task<List<Product>> GetAllProducts();
    }
}
