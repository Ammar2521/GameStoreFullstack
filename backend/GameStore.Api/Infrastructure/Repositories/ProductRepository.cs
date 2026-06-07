using GameStore.Api.Domain.Entities;
using GameStore.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Infrastructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Product>> GetAllWithCategoryAsync()
    {
        return await Context.Products
            .Include(p => p.Category)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdWithCategoryAsync(int id)
    {
        return await Context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
