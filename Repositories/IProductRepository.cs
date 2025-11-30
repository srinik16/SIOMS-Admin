using SIOMSAdmin.Models;

namespace SIOMSAdmin.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync(string? search = null, string? category = null);
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
        Task<bool> ExistsByNameAsync(string name, int? excludingId = null);
    }
}