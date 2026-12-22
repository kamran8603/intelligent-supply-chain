using SupplyChain.Application.DTOs.Category;
using SupplyChain.Application.Interfaces;
using SupplyChain.Domain.Entities;

namespace SupplyChain.Application.Services
{
    public class CategoryService:ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CategoryName))
            {
                throw new ArgumentException("categoryName is required");
            }
            bool exists = await _categoryRepository.ExistsByCategory(dto.CategoryName);
                if (exists)
            {
                throw new ArgumentException("category Already exists");
            }
            var category = new Category
            {
                CategoryName = dto.CategoryName,
                Description = dto.Description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow

            };
            await _categoryRepository.AddCategory(category);
            return new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive
            };
        }
        public async Task <List<CategoryResponseDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetCategory();
            return categories.Select(c => new CategoryResponseDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                IsActive = c.IsActive
            }).ToList();
        }
        public async Task <CategoryResponseDto?> GetCategoryByIdAsync(int categoryId)
        {
            var category = await _categoryRepository.GetByIdCategory(categoryId);
            if(category == null)
            {
                return null;
            }
            return new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive
            };
            

        }
        public async Task<CategoryResponseDto?> UpdateCategoryAsync(int categoryId,UpdateCategoryDto dto)
        {
            var category = await _categoryRepository.GetByIdCategory(categoryId);
            if(category == null)
            {
                return null;
            }
            if (string.IsNullOrWhiteSpace(dto.CategoryName))
            {
                throw new ArgumentException("Category name is required");
            }
            bool exists = await _categoryRepository.ExistsByCategoryForUpdate(dto.CategoryName,categoryId);
            if (exists)
            {
                throw new ArgumentException("category already exists");
            }
            category.CategoryName = dto.CategoryName;
            category.Description = dto.Description;
            category.UpdatedAt = DateTime.UtcNow;
            await _categoryRepository.UpdateCategory(category);
            return new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive

            };
        }
        public async Task<bool> DeactivateCategoryAsync(int categoryId)
        {
            var category = await _categoryRepository.GetByIdCategory(categoryId);
            if (category == null)
            {
                return false;
            }
            category.IsActive = false;
            category.UpdatedAt = DateTime.UtcNow;
            await _categoryRepository.UpdateCategory(category);
            return true;
        }
        
    }
}
