using Products1.Application.DTOs;
using Products1.Infrastucture.Data.Model;
using Products1.Infrastucture.Repository.Interfaces;
using Products1.Infrastucture.Services.Interfaces;

namespace Products1.Infrastucture.Services.Implementation
{
    public class ProductService : IProductService
    {

        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Task<int> AddProduct(AddProductDTO product)
        {
            var prd = new Product
            {
                Name = product.Name,
                Brand = product.Brand,
                Model = product.Model,
                Description = product.Description,
                Specifications = product.Specifications,
                Price = product.Price
            };
           return _productRepository.AddProduct(prd); 
        }

        public async Task<int> DeleteProduct(int id)
        {
            var prdDB = await _getProductById(id);
            if (prdDB == null)
            {
                return -1;
            }
            else
            {
               return await _productRepository.DeleteProduct(prdDB);
            }
        }

        public async Task<List<ProductDTO>> GetAllProducts()
        {
           var ProductList =  await _productRepository.GetAllProducts();
            
           var listPrdDto    = new List<ProductDTO>();
              
                foreach (var Product in ProductList)
                {
                    var prdDTO = new ProductDTO
                    {
                        Id = Product.Id,
                        Name = Product.Name,
                        Brand = Product.Brand,
                        Model = Product.Model,
                        Description = Product.Description,
                        Specifications = Product.Specifications,
                        Price = Product.Price
                    };
                    listPrdDto.Add(prdDTO);
                }
                return listPrdDto;
            
        }

        public async Task<ProductDTO?> GetProductById(int id)
        {
            var prd = await _productRepository.GetProductById(id);
            if (prd == null)
            {
                return null;
            }
            else
            {
                var prdDTO = new ProductDTO
                {
                    Id = prd.Id,
                    Name = prd.Name,
                    Brand = prd.Brand,
                    Model = prd.Model,
                    Description = prd.Description,
                    Specifications = prd.Specifications,
                    Price = prd.Price
                };
                return prdDTO;

            }
        }
        private async Task<Product?> _getProductById(int id)
        {
            var prd = await _productRepository.GetProductById(id);
            if (prd == null)
            {
                return null;
            }
            else
            {

                return prd;

            }
        }

            public async Task<int> UpdateProduct(UpdateProductDTO product)
        {
         var  prdDB = await _getProductById(product.Id);
            if (prdDB == null)
            {
                return -1;
            }
            else
            {
                prdDB.Name = product.Name;
                prdDB.Description = product.Description;
                return await _productRepository.UpdateProduct(prdDB);
            }
        }
    }
}
