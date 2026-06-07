using GameStore.Api.Application.DTOs;

namespace GameStore.Api.Application.Services;

public interface IProductService
{
    Task<List<ProductResponseDto>> GetAllAsync();
    Task<ProductResponseDto?> GetByIdAsync(int id);
    Task<ProductResponseDto> CreateAsync(ProductRequestDto request);
    Task<bool> UpdateAsync(int id, ProductRequestDto request);
    Task<bool> DeleteAsync(int id);
}
