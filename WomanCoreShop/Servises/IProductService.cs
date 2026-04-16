using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WomanCoreShop.Models;

namespace WomanCoreShop.Servises
{
    public interface IProductService
    {
        Task<List<ProductEntity>> GetAllAsync();
        Task<ProductEntity?> GetByIdAsync(Guid id);
        Task AddAsync(ProductEntity product);
        Task UpdateAsync(ProductEntity product);
        Task DeleteAsync(Guid id);
    }
}
