using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WomanCoreShop.Models;

namespace WomanCoreShop.Servises
{
    public interface ICategoryService
    {
        Task<List<CategoryEntity>> GetAllAsync();
        Task<CategoryEntity?> GetByIdAsync(Guid id);
        Task AddAsync(CategoryEntity category);
        Task UpdateAsync(CategoryEntity category);
        Task DeleteAsync(Guid id);
    }
}