using SupplyChain.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SupplyChain.Application.Interfaces
{
    public interface ICategoryRepository
    {
        Task AddCategory(Category category);
        Task <List<Category>> GetCategory();
        Task<Category?> GetByIdCategory(int categoryId);
        Task UpdateCategory(Category category);
        Task<bool> ExistsByCategory(string categoryName);
        Task<bool> ExistsByCategoryForUpdate(string categoryName, int categoryId);
    }
}
