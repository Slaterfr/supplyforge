using SupplyForge.Domain.Entities;
using SupplyForge.App.DTOs;

namespace SupplyForge.App.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetProducts();

        Task<Product> GetProductByIdAsync(Guid Id);
        Task AddProductAsync(ProductDTO product);
        Task UpdateProductAsync(Guid id, ProductDTO data);
        Task DeleteProductAsync(Guid id);
    }
}
