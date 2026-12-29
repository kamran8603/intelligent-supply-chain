using Microsoft.AspNetCore.Mvc;
using SupplyChain.Application.DTOs.Category;
using SupplyChain.Application.Interfaces;

namespace SupplyChain.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryControllers : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryControllers(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            CreateCategoryDto dto)
        {
            var category = await _categoryService
                .CreateCategoryAsync(dto);

            return CreatedAtAction(
                nameof(CategoryById),
                new { categoryId = category.CategoryId },
                category);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryService
                .GetAllCategoriesAsync();

            return Ok(categories);
        }

        [HttpGet("{categoryId}")]
        public async Task<IActionResult> CategoryById(int categoryId)
        {
            var category = await _categoryService
                .GetCategoryByIdAsync(categoryId);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpPut("{categoryId}")]
        public async Task<IActionResult> UpdateCategory(
            int categoryId, UpdateCategoryDto dto)
        {
            var updateCategory = await _categoryService
                .UpdateCategoryAsync(categoryId, dto);

            if (updateCategory == null)
            {
                return NotFound();
            }

            return Ok(updateCategory);
        }

        [HttpDelete("{categoryId}")]
        public async Task<IActionResult> DeleteCategory(int categoryId)
        {
            var delete = await _categoryService
                .DeactivateCategoryAsync(categoryId);

            if (!delete)
            {
                return NotFound();
            }

            return Ok(delete);
        }
    }
}