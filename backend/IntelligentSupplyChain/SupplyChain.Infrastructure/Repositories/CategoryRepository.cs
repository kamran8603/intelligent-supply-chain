using Microsoft.EntityFrameworkCore;
using SupplyChain.Application.Interfaces;
using SupplyChain.Domain.Entities;
using SupplyChain.Infrastructure.Data;


namespace SupplyChain.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;
        public  CategoryRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddCategory(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Category>> GetCategory()
        {
            return await _context.Categories.ToListAsync();
        }
        public async Task<Category?> GetByIdCategory(int categoryId)
        {
            return await _context.Categories.FindAsync(categoryId);
        }
        public async Task UpdateCategory(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

        }
        public async Task<bool> ExistsByCategory(string categoryName)
        {
            return await _context.Categories.AnyAsync(c => c.CategoryName == categoryName);
        }
        public async Task<bool> ExistsByCategoryForUpdate(string categoryName, int categoryId)
        {
            return await _context.Categories.AnyAsync(c =>
             c.CategoryName == categoryName && 
             c.CategoryId != categoryId
            );
         
        }
    }
}
