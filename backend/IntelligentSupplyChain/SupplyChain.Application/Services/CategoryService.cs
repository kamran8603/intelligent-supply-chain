using SupplyChain.Application.DTOs.Category;
using SupplyChain.Application.Interfaces;
using SupplyChain.Application.Exceptions;
using SupplyChain.Domain.Entities;

namespace SupplyChain.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // CREATE CATEGORY
        public async Task<CategoryResponseDto> CreateCategoryAsync(
            CreateCategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CategoryName))
            {
                throw new ArgumentException("Category name is required");
            }

            string categoryName = dto.CategoryName.Trim();

            if (categoryName.Length > 100)
            {
                throw new ArgumentException(
                    "Category name cannot exceed 100 characters");
            }

            if (dto.Description != null && dto.Description.Length > 500)
            {
                throw new ArgumentException(
                    "Description cannot exceed 500 characters");
            }

            bool exists = await _categoryRepository
                .ExistsByCategory(categoryName);

            if (exists)
            {
                throw new ConflictException("Category already exists");
            }

            var category = new Category
            {
                CategoryName = categoryName,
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
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }

        // GET ALL CATEGORIES
        public async Task<List<CategoryResponseDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetCategory();

            return categories.Select(c => new CategoryResponseDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt

            }).ToList();
        }

        // GET CATEGORY BY ID
        public async Task<CategoryResponseDto?> GetCategoryByIdAsync(
            int categoryId)
        {
            var category = await _categoryRepository
                .GetByIdCategory(categoryId);

            if (category == null)
            {
                return null;
            }

            return new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }

        // UPDATE CATEGORY
        public async Task<CategoryResponseDto?> UpdateCategoryAsync(
            int categoryId, UpdateCategoryDto dto)
        {
            var category = await _categoryRepository
                .GetByIdCategory(categoryId);

            if (category == null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(dto.CategoryName))
            {
                throw new ArgumentException("Category name is required");
            }

            string categoryName = dto.CategoryName.Trim();

            if (categoryName.Length > 100)
            {
                throw new ArgumentException(
                    "Category name cannot exceed 100 characters");
            }

            if (dto.Description != null && dto.Description.Length > 500)
            {
                throw new ArgumentException(
                    "Description cannot exceed 500 characters");
            }

            bool exists = await _categoryRepository
                .ExistsByCategoryForUpdate(categoryName, categoryId);

            if (exists)
            {
                throw new ConflictException("Category already exists");
            }

            category.CategoryName = categoryName;
            category.Description = dto.Description;
            category.UpdatedAt = DateTime.UtcNow;

            await _categoryRepository.UpdateCategory(category);

            return new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }

        // DEACTIVATE CATEGORY
        public async Task<bool> DeactivateCategoryAsync(int categoryId)
        {
            var category = await _categoryRepository
                .GetByIdCategory(categoryId);

            if (category == null)
            {
                return false;
            }

            if (!category.IsActive)
            {
                return true;
            }

            category.IsActive = false;
            category.UpdatedAt = DateTime.UtcNow;

            await _categoryRepository.UpdateCategory(category);

            return true;
        }
    }
}