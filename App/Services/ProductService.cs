using Microsoft.EntityFrameworkCore;
using SupplyForge.Infrastructure;
using SupplyForge.Domain.Entities;
using SupplyForge.Database;
using SupplyForge.App;
using SupplyForge.App.Interfaces;
using SupplyForge.App.DTOs;


namespace SupplyForge.App.Services
{
    public class ProductService : IProductService

    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUser _user;
        private readonly ICacheService _cache;
        public ProductService(ApplicationDbContext context, ICurrentUser user, ICacheService cache)
        {
            _context = context;
            _user = user;
            _cache = cache;
        }
        public async Task<List<Product>> GetProducts()
        {
            var products = await _cache.GetAsync<List<Product>>($"products:{_user.CompanyId}");
            if (products != null)
            {
                return products;
            }
            var newProducts = await _context.Products.Take(100).ToListAsync();
            await _cache.SetAsync($"products:{_user.CompanyId}", newProducts, DateTime.UtcNow.AddHours(1));
            return newProducts;
        }
        public async Task<Product> GetProductByIdAsync(Guid id)
        {
            return await _context.Products.FindAsync(id);
        }
        public async Task AddProductAsync(ProductDTO data)
        {
            var product = new Product
            (
                data.Name,
                _user.CompanyId,
                data.Description,
                data.Price,
                data.Weight
            );

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateProductAsync(Guid id, ProductDTO data)
        {

            await _context.Products.Where(p => p.Id == id)
                .ExecuteUpdateAsync(p => p
                    .SetProperty(p => p.Name, data.Name)
                    .SetProperty(p => p.Description, data.Description)
                    .SetProperty(p => p.Price, data.Price)
                    .SetProperty(p => p.Weight, data.Weight));
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}
