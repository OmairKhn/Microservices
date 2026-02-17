using Products1.Application.DTOs;
using Products1.Infrastucture.Data.Model;

namespace Products1.Infrastucture.Services.Interfaces
{
    public interface IProductService
    {
        public Task<int> AddProduct(AddProductDTO product);

        public Task<int> UpdateProduct(UpdateProductDTO product);

        public Task<int> DeleteProduct(int id);

        public Task<ProductDTO?> GetProductById(int id);

        public Task<List<ProductDTO>> GetAllProducts();
    }
}
