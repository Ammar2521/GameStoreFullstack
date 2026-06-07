using GameStore.Api.Application.DTOs;

namespace GameStore.Api.Application.Services;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetAllAsync();
    Task<CategoryResponseDto?> GetByIdAsync(int id);
    Task<CategoryResponseDto> CreateAsync(CategoryRequestDto request);
    Task<bool> UpdateAsync(int id, CategoryRequestDto request);
    Task<bool> DeleteAsync(int id);
}
