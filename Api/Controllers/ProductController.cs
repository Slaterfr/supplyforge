using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using SupplyForge.App.Interfaces;
using SupplyForge.App.DTOs;

namespace SupplyForge.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetProducts();
            return Ok(products);
        }

        // [Authorize(Policy = "permissions.create")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductDTO product)
        {
            if (product == null)
            {
                return BadRequest("Product cannot be null.");
            }
            await _productService.AddProductAsync(product);
            return CreatedAtAction(nameof(GetProducts), new { id = product.Name }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct([FromRoute] Guid id, [FromBody] ProductDTO data)
        {
            if (data == null || id == Guid.Empty)
            {
                return BadRequest("Invalid product data.");
            }

            await _productService.UpdateProductAsync(id, data);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Invalid product ID.");
            }
            await _productService.DeleteProductAsync(id);
            return NoContent();
        }
    }
}
