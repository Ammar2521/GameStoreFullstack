using GameStore.Api.Domain.Entities;

namespace GameStore.Api.Infrastructure.Repositories;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<List<Product>> GetAllWithCategoryAsync();
    Task<Product?> GetByIdWithCategoryAsync(int id);
}
