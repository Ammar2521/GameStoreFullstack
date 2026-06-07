using GameStore.Api.Domain.Entities;

namespace GameStore.Api.Infrastructure.Repositories;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<bool> HasProductsAsync(int categoryId);
}
