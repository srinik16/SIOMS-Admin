using Microsoft.AspNetCore.Mvc;
using SIOMSAdmin.Models;
using SIOMSAdmin.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace SIOMSAdmin.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductRepository _repo;

        public ProductController(IProductRepository repo)
        {
            _repo = repo;
        }

        /// <summary>
        /// Lists products with optional filtering.
        /// </summary>
        /// <param name="search">Optional product name substring to search.</param>
        /// <param name="category">Optional category to filter.</param>
        /// <returns>Index view with product collection.</returns>
        public async Task<IActionResult> Index(string? search, string? category)
        {
            var products = await _repo.GetAllAsync(search, category);
            ViewBag.Search = search;
            ViewBag.Category = category;
            return View(products);
        }

        /// <summary>
        /// Returns the create product form.
        /// </summary>
        /// <returns>Create view.</returns>
        public IActionResult Create()
        {
            return View(new Product());
        }

        /// <summary>
        /// Creates a new product.
        /// </summary>
        /// <param name="product">Product payload from the form.</param>
        /// <returns>Redirects to index on success, otherwise returns the create view with validation errors.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (await _repo.ExistsByNameAsync(product.Name))
            {
                ModelState.AddModelError("Name", "Product name must be unique.");
            }

            if (!ModelState.IsValid)
                return View(product);

            await _repo.AddAsync(product);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Returns the edit form for a product.
        /// </summary>
        /// <param name="id">Product ID to edit.</param>
        /// <returns>Edit view for the product or NotFound.</returns>
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        /// <summary>
        /// Updates an existing product.
        /// </summary>
        /// <param name="id">Product ID in route.</param>
        /// <param name="product">Updated product fields from the form.</param>
        /// <returns>Redirects to index on success, otherwise returns the edit view with validation errors.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.ProductId) return BadRequest();

            if (await _repo.ExistsByNameAsync(product.Name, id))
            {
                ModelState.AddModelError("Name", "Product name must be unique.");
            }

            if (!ModelState.IsValid)
                return View(product);

            // Load existing entity and update allowed fields to preserve CreatedDate
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Name = product.Name;
            existing.Category = product.Category;
            existing.UnitPrice = product.UnitPrice;
            existing.StockQuantity = product.StockQuantity;

            await _repo.UpdateAsync(existing);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Deletes a product.
        /// </summary>
        /// <param name="id">Product ID to delete.</param>
        /// <returns>Redirects to index after delete.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Shows product details.
        /// </summary>
        /// <param name="id">Product ID to view.</param>
        /// <returns>Details view or NotFound.</returns>
        public async Task<IActionResult> Details(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }
    }
}