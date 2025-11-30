using SIOMSAdmin.Models;
using SIOMSAdmin.Repositories;
using SIOMSAdmin.Tests.Fakes;
using Xunit;

namespace SIOMSAdmin.Tests.Repositories
{
    public class ProductRepositoryTests
    {
        private IProductRepository CreateRepo() => new FakeProductRepository();

        [Fact]
        public async Task AddAsync_SetsCreatedDate_AndPersists()
        {
            var repo = CreateRepo();
            var p = new Product { Name = "A", Category = "C", UnitPrice = 10m, StockQuantity = 1 };

            await repo.AddAsync(p);

            var saved = (await repo.GetAllAsync()).First();
            Assert.Equal("A", saved.Name);
            Assert.True(saved.CreatedDate > DateTime.MinValue);
        }

        [Fact]
        public async Task ExistsByNameAsync_DetectsDuplicates_AndExcludingId()
        {
            var repo = CreateRepo();
            await repo.AddAsync(new Product { Name = "A", Category = "C", UnitPrice = 10m, StockQuantity = 1 });
            await repo.AddAsync(new Product { Name = "B", Category = "C", UnitPrice = 10m, StockQuantity = 1 });

            Assert.True(await repo.ExistsByNameAsync("A"));
            var id = (await repo.GetAllAsync()).First(x => x.Name == "A").ProductId;
            Assert.False(await repo.ExistsByNameAsync("A", id));
        }

        [Fact]
        public async Task GetAllAsync_FiltersAndOrders()
        {
            var repo = CreateRepo();
            await repo.AddAsync(new Product { Name = "Apple", Category = "Fruit", UnitPrice = 1m, StockQuantity = 5, CreatedDate = DateTime.UtcNow.AddDays(-1) });
            await repo.AddAsync(new Product { Name = "Banana", Category = "Fruit", UnitPrice = 2m, StockQuantity = 15, CreatedDate = DateTime.UtcNow });
            await repo.AddAsync(new Product { Name = "Carrot", Category = "Veg", UnitPrice = 3m, StockQuantity = 20, CreatedDate = DateTime.UtcNow.AddDays(-2) });

            var all = await repo.GetAllAsync();
            Assert.Equal(new[] { "Banana", "Apple", "Carrot" }, all.Select(x => x.Name).ToArray());

            var fruits = await repo.GetAllAsync("a", "Fruit");
            Assert.All(fruits, x => Assert.Equal("Fruit", x.Category));
            Assert.Contains(fruits, x => x.Name == "Banana");
        }

        [Fact]
        public async Task UpdateAsync_PreservesCreatedDate()
        {
            var repo = CreateRepo();
            var created = DateTime.UtcNow.AddDays(-3);
            await repo.AddAsync(new Product { Name = "Old", Category = "Cat", UnitPrice = 10m, StockQuantity = 5, CreatedDate = created });

            var entity = (await repo.GetAllAsync()).First();
            entity.Name = "New";
            await repo.UpdateAsync(entity);

            var saved = (await repo.GetAllAsync()).First();
            Assert.Equal(created, saved!.CreatedDate);
            Assert.Equal("New", saved!.Name);
        }

        [Fact]
        public async Task DeleteAsync_RemovesEntity()
        {
            var repo = CreateRepo();
            await repo.AddAsync(new Product { Name = "ToDelete", Category = "Cat", UnitPrice = 10m, StockQuantity = 5, CreatedDate = DateTime.UtcNow });

            var entity = (await repo.GetAllAsync()).First();
            await repo.DeleteAsync(entity.ProductId);

            Assert.Empty(await repo.GetAllAsync());
        }
    }
}
