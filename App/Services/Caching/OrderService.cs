using SupplyForge.App;
using SupplyForge.Domain.Entities;
using SupplyForge.App.Interfaces;
using SupplyForge.App.DTOs;
using SupplyForge.Database;
using Microsoft.EntityFrameworkCore;

namespace SupplyForge.App.Services.Caching
{
    public class OrderService
    {
        public readonly DbContext _context;

        public OrderService(DbContext context)
        {
            _context = context;
        }


    }
}
