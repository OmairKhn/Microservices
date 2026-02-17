using Microsoft.EntityFrameworkCore;
using Products1.Infrastucture.Data.Model;
using Products1.Infrastucture.Data.Sql;
using Products1.Infrastucture.Repository.Interfaces;

namespace Products1.Infrastucture.Repository.Implementation
{
    public class ProductRepository : IProductRepository
    {
        private AppDbContext _context;
        private Product product;

        public ProductRepository(AppDbContext appDbContext)
        {
            _context= appDbContext;
        }
       async Task<int> IProductRepository.AddProduct(Product product)
        {
          _context.Products.Add(product);
            return await _context.SaveChangesAsync();
        }

        async Task<int> IProductRepository.UpdateProduct(Product product)
        {
            return await _context.SaveChangesAsync();
            
        }

        async Task<int> IProductRepository.DeleteProduct(Product product)
        {
            _context.Products.Remove(product);
            return await _context.SaveChangesAsync();
        }

        public async Task<Product?> GetProductById(int id)       
        {
                                                                //return product or return null
            product = await _context.Products.FindAsync(id);   //Which is exactly what FindAsync already does
            return product !=null ? product :null;
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _context.Products.ToListAsync();
        }


        /* public async Task<Product?> GetProductById(int id)
         {
             return await _context.Products.FindAsync(id);
         }*/

    }
}   
