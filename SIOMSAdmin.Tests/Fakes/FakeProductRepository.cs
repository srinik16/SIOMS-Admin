using SIOMSAdmin.Models;
using SIOMSAdmin.Repositories;

namespace SIOMSAdmin.Tests.Fakes
{
    public class FakeProductRepository : IProductRepository
    {
        private readonly List<Product> _store = new();
        private int _nextId = 1;

        public Task AddAsync(Product product)
        {
            product.ProductId = _nextId++;
            if (product.CreatedDate == default)
                product.CreatedDate = DateTime.UtcNow;
            _store.Add(product);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var p = _store.FirstOrDefault(x => x.ProductId == id);
            if (p != null) _store.Remove(p);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsByNameAsync(string name, int? excludingId = null)
        {
            return Task.FromResult(_store.Any(x => x.Name == name && (!excludingId.HasValue || x.ProductId != excludingId.Value)));
        }

        public Task<IEnumerable<Product>> GetAllAsync(string? search = null, string? category = null)
        {
            IEnumerable<Product> q = _store;
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(category))
                q = q.Where(p => p.Category == category);
            q = q.OrderByDescending(p => p.CreatedDate);
            return Task.FromResult(q);
        }

        public Task<Product?> GetByIdAsync(int id)
        {
            return Task.FromResult(_store.FirstOrDefault(x => x.ProductId == id));
        }

        public Task UpdateAsync(Product product)
        {
            var existing = _store.FindIndex(x => x.ProductId == product.ProductId);
            if (existing >= 0)
            {
                var preservedCreated = _store[existing].CreatedDate;
                _store[existing] = product;
                _store[existing].CreatedDate = preservedCreated;
            }
            return Task.CompletedTask;
        }
    }
}