using SupplyChain.Application.DTOs.Category;


namespace SupplyChain.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto dto);
        Task<List<CategoryResponseDto>> GetAllCategoriesAsync();
        Task<CategoryResponseDto?> GetCategoryByIdAsync(int categoryId);
        Task<CategoryResponseDto?> UpdateCategoryAsync(int categoryId, UpdateCategoryDto dto);
        Task<bool> DeactivateCategoryAsync(int categoryId);
    }
}
