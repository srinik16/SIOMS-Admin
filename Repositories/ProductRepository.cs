using Microsoft.EntityFrameworkCore;
using SIOMSAdmin.Data;
using SIOMSAdmin.Models;

namespace SIOMSAdmin.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _db;

        public ProductRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Product product)
        {
            product.CreatedDate = DateTime.Now;
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.Products.FindAsync(id);
            if (entity != null)
            {
                _db.Products.Remove(entity);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Product>> GetAllAsync(string? search = null, string? category = null)
        {
            var query = _db.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(p => p.Category == category);
            }

            return await query.OrderByDescending(p => p.CreatedDate).ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Products.FindAsync(id);
        }

        public async Task UpdateAsync(Product product)
        {
            _db.Products.Update(product);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> ExistsByNameAsync(string name, int? excludingId = null)
        {
            if (excludingId.HasValue)
            {
                return await _db.Products.AnyAsync(p => p.Name == name && p.ProductId != excludingId.Value);
            }
            return await _db.Products.AnyAsync(p => p.Name == name);
        }
    }
}