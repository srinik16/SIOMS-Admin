using Microsoft.AspNetCore.Mvc;
using SIOMSAdmin.Controllers;
using SIOMSAdmin.Models;
using SIOMSAdmin.Repositories;
using SIOMSAdmin.Tests.Fakes;
using Xunit;

namespace SIOMSAdmin.Tests.Controllers
{
    public class ProductControllerTests
    {
        private ProductController CreateController(IProductRepository repo)
        {
            return new ProductController(repo);
        }

        [Fact]
        public async Task Index_ReturnsView_WithModel_AndViewBag()
        {
            var repo = new FakeProductRepository();
            await repo.AddAsync(new Product { Name = "N", UnitPrice = 1m, StockQuantity = 0, Category = "c" });
            var ctrl = CreateController(repo);

            var result = await ctrl.Index("N", "c") as ViewResult;
            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<Product>>(result!.Model);
            Assert.Equal("N", ctrl.ViewBag.Search);
            Assert.Equal("c", ctrl.ViewBag.Category);
        }

        [Fact]
        public async Task Create_Post_DuplicateName_ReturnsView_WithError()
        {
            var repo = new FakeProductRepository();
            await repo.AddAsync(new Product { Name = "dup", UnitPrice = 1m, StockQuantity = 0 });
            var ctrl = CreateController(repo);
            var p = new Product { Name = "dup", UnitPrice = 1m, StockQuantity = 0 };

            var result = await ctrl.Create(p) as ViewResult;
            Assert.NotNull(result);
            Assert.False(ctrl.ModelState.IsValid);
            Assert.True(ctrl.ModelState.ContainsKey("Name"));
        }

        [Fact]
        public async Task Create_Post_Valid_RedirectsToIndex()
        {
            var repo = new FakeProductRepository();
            var ctrl = CreateController(repo);
            var p = new Product { Name = "ok", UnitPrice = 1m, StockQuantity = 0 };

            var result = await ctrl.Create(p) as RedirectToActionResult;
            Assert.NotNull(result);
            Assert.Equal("Index", result!.ActionName);
        }

        [Fact]
        public async Task Edit_Get_NotFound_WhenMissing()
        {
            var repo = new FakeProductRepository();
            var ctrl = CreateController(repo);

            var result = await ctrl.Edit(1);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Edit_Post_IdMismatch_BadRequest()
        {
            var repo = new FakeProductRepository();
            var ctrl = CreateController(repo);
            var p = new Product { ProductId = 2, Name = "n", UnitPrice = 1m, StockQuantity = 1 };

            var result = await ctrl.Edit(1, p);
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Edit_Post_DuplicateName_ReturnsView_WithError()
        {
            var repo = new FakeProductRepository();
            await repo.AddAsync(new Product { Name = "dup", UnitPrice = 1m, StockQuantity = 1 });
            var ctrl = CreateController(repo);
            var p = new Product { ProductId = 1, Name = "dup", UnitPrice = 1m, StockQuantity = 1 };

            var result = await ctrl.Edit(1, p) as ViewResult;
            Assert.NotNull(result);
            Assert.False(ctrl.ModelState.IsValid);
            Assert.True(ctrl.ModelState.ContainsKey("Name"));
        }

        [Fact]
        public async Task Edit_Post_Valid_Updates_AndRedirects()
        {
            var repo = new FakeProductRepository();
            await repo.AddAsync(new Product { Name = "old", UnitPrice = 1m, StockQuantity = 1, CreatedDate = DateTime.UtcNow.AddDays(-1) });
            var ctrl = CreateController(repo);

            var p = new Product { ProductId = 1, Name = "ok", UnitPrice = 2m, StockQuantity = 3 };
            var result = await ctrl.Edit(1, p) as RedirectToActionResult;
            Assert.NotNull(result);
            Assert.Equal("Index", result!.ActionName);
        }

        [Fact]
        public async Task Delete_Post_RedirectsToIndex()
        {
            var repo = new FakeProductRepository();
            await repo.AddAsync(new Product { Name = "x", UnitPrice = 1m, StockQuantity = 1 });
            var ctrl = CreateController(repo);

            var result = await ctrl.Delete(1) as RedirectToActionResult;
            Assert.NotNull(result);
            Assert.Equal("Index", result!.ActionName);
        }

        [Fact]
        public async Task Details_ReturnsView_WhenFound()
        {
            var repo = new FakeProductRepository();
            await repo.AddAsync(new Product { Name = "p", UnitPrice = 1m, StockQuantity = 1 });
            var ctrl = CreateController(repo);

            var result = await ctrl.Details(1) as ViewResult;
            Assert.NotNull(result);
            Assert.IsType<Product>(result!.Model);
        }

        [Fact]
        public async Task Details_NotFound_WhenMissing()
        {
            var repo = new FakeProductRepository();
            var ctrl = CreateController(repo);

            var result = await ctrl.Details(1);
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
