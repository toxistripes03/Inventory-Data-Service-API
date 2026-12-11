
using Microsoft.AspNetCore.Mvc;
using InventoryDataService.Models;
using InventoryDataService.Repositories;
using InventoryDataService.Services;

namespace InventoryDataService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductRepository _repository;
        private readonly ProductCacheService _cacheService;

        public ProductsController(
            ProductRepository repository,
            ProductCacheService cacheService)
        {
            _repository = repository;
            _cacheService = cacheService;
        }

        // 1. GET: api/products
        // Retrieve all products using memory cache
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = _cacheService.GetAllProducts();

            return Ok(products);
        }

        // 2. GET: api/products/1
        // Retrieve a product by ID
        [HttpGet("{id:int}")]
        public IActionResult GetProductById(int id)
        {
            var product = _repository.GetProductById(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            return Ok(product);
        }

        // 3. POST: api/products
        // Create a new product
        [HttpPost]
        public IActionResult AddProduct([FromBody] Product product)
        {
            int productId = _repository.AddProduct(product);

            _cacheService.InvalidateCache();

            var createdProduct =
                _repository.GetProductById(productId);

            return CreatedAtAction(
                nameof(GetProductById),
                new { id = productId },
                createdProduct);
        }

        // 4. PUT: api/products/1
        // Update an existing product
        [HttpPut("{id:int}")]
        public IActionResult UpdateProduct(
            int id, [FromBody] Product product)
        {
            bool updated =
                _repository.UpdateProduct(id, product);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            _cacheService.InvalidateCache();

            return Ok(new
            {
                message = "Product updated successfully."
            });
        }

        // 5. DELETE: api/products/1
        // Delete a product
        [HttpDelete("{id:int}")]
        public IActionResult DeleteProduct(int id)
        {
            bool deleted = _repository.DeleteProduct(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            _cacheService.InvalidateCache();

            return Ok(new
            {
                message = "Product deleted successfully."
            });
        }

        // 6. PUT: api/products/1/stock?quantity=25
        // Update stock using a database transaction
        [HttpPut("{id:int}/stock")]
        public IActionResult UpdateStock(
            int id, [FromQuery] int? quantity)
        {
            if (quantity == null || quantity < 0)
            {
                return BadRequest(new
                {
                    message = "Provide a valid non-negative quantity."
                });
            }

            bool updated = _repository.UpdateStock(
                id, quantity.Value);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            _cacheService.InvalidateCache();

            return Ok(new
            {
                message = "Stock updated successfully.",
                productId = id,
                newQuantity = quantity.Value
            });
        }

        // 7. GET: api/products/1/history
        // Retrieve product stock history
        [HttpGet("{id:int}/history")]
        public IActionResult GetStockHistory(int id)
        {
            var product = _repository.GetProductById(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            var history = _repository.GetStockHistory(id);

            return Ok(history);
        }
    }
}
