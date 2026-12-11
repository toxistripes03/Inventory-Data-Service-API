
using Microsoft.Extensions.Caching.Memory;
using InventoryDataService.Models;
using InventoryDataService.Repositories;

namespace InventoryDataService.Services
{
    public class ProductCacheService
    {
        private readonly IMemoryCache _cache;
        private readonly ProductRepository _repository;
        private readonly ILogger<ProductCacheService> _logger;
        private readonly TimeSpan _expiration;

        private const string CacheKey = "AllProducts";

        private readonly object _cacheLock = new();

        public ProductCacheService(
            IMemoryCache cache,
            ProductRepository repository,
            IConfiguration configuration,
            ILogger<ProductCacheService> logger)
        {
            _cache = cache;
            _repository = repository;
            _logger = logger;

            int minutes = configuration.GetValue<int>(
                "CacheSettings:ExpirationMinutes", 5);

            _expiration = TimeSpan.FromMinutes(
                Math.Max(1, minutes));
        }

        // Retrieve products using memory cache
        public List<Product> GetAllProducts()
        {
            lock (_cacheLock)
            {
                if (_cache.TryGetValue(
                    CacheKey, out List<Product>? products)
                    && products != null)
                {
                    _logger.LogInformation(
                        "Cache HIT: Products loaded from memory.");

                    return products;
                }

                _logger.LogInformation(
                    "Cache MISS: Loading products from database.");

                products = _repository.GetAllProducts();

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(_expiration);

                _cache.Set(CacheKey, products, cacheOptions);

                return products;
            }
        }

        // Remove cached data after database changes
        public void InvalidateCache()
        {
            lock (_cacheLock)
            {
                _cache.Remove(CacheKey);

                _logger.LogInformation(
                    "Product cache invalidated successfully.");
            }
        }
    }
}