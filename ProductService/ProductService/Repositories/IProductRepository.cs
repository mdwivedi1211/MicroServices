using ProductService.DTO;
using ProductService.Models;

namespace ProductService.Repositories
{
    public interface IProductRepository
    {
        public Task<IEnumerable<Product>> GetAllProductsAsync();
        public Task<Product?> GetProductByIdAsync(int id);
        public Task<int> CreateProductAsync(CreateProductDTO product);
        public Task<string> UpdateProductAsync(UpdateProductDTO product);
        public Task<bool> DeleteProductAsync(int id);
    }
}
