using GameStore.Api.Domain.Entities;
using GameStore.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Infrastructure.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<bool> HasProductsAsync(int categoryId)
    {
        return await Context.Products.AnyAsync(p => p.CategoryId == categoryId);
    }
}
