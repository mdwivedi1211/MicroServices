
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.DTO;
using ProductService.Models;

namespace ProductService.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDBContext _context;

        public ProductRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products.Where(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<int> CreateProductAsync(CreateProductDTO product)
        {
            var productEntity = new Product
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Quantity = product.Quantity,
                Category = product.Category,
                IsActive = product.IsActive,
                CreatedDate = DateTime.UtcNow
            };
            _context.Products.Add(productEntity);
            await _context.SaveChangesAsync();
            return productEntity.Id;
        }

        public async Task<string> UpdateProductAsync(UpdateProductDTO product)
        {
            var existingProduct = await _context.Products.Where(p => p.Id == product.Id).FirstOrDefaultAsync();
            if(existingProduct == null)
            {
                return "Product not found";
            }
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Quantity = product.Quantity;
            existingProduct.Category = product.Category;
            existingProduct.IsActive = product.IsActive;
            _context.Products.Update(existingProduct);
            await _context.SaveChangesAsync();
            return "Product updated successfully";
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var existingProduct = await _context.Products.Where(p => p.Id == id).FirstOrDefaultAsync();
            if (existingProduct == null)
            {
                return false;
            }
            _context.Products.Remove(existingProduct);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
