using Microsoft.AspNetCore.Mvc;
using ProductService.Repositories;
using ProductService.DTO;
using ProductService.Models;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet("GetAllProduct")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetAllProduct()
        {
            var products = await _productRepository.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("GetAllProductById")]
        public async Task<ActionResult<ProductDTO>> GetProductById(int id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost("SaveProduct")]
        public async Task<ActionResult<int>> SaveProduct([FromBody] CreateProductDTO product)
        {
            if (product != null)
            {
                var productId = await _productRepository.CreateProductAsync(product);
                return Ok(productId);
            }
            else
            {
                return BadRequest("Product Id Empty");
            }
            
        }

        [HttpPut("UpdateProduct")]
        public async Task<ActionResult<string>> UpdateProduct([FromBody] UpdateProductDTO product)
        {
            var existingProduct = await _productRepository.GetProductByIdAsync(product.Id);
            if(existingProduct == null)
            {
                return BadRequest("Product Not Found");
            }
            await _productRepository.UpdateProductAsync(product);
            return Ok("Product Updated Successfully");
        }

        [HttpDelete("DeleteProduct")]
        public async Task<ActionResult<bool>> DeleteProduct(int id)
        {
            var existingProduct = await _productRepository.GetProductByIdAsync(id);
            if (existingProduct == null)
            {
                return BadRequest("Product Not Found");
            }
            await _productRepository.DeleteProductAsync(id);
            return Ok("Product Deleted Successfully");
        }

    }
}
