using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using MyCSharpProject.Utilities;

namespace MyCSharpProject.Services
{
    /// <summary>
    /// Simple in-memory cache service
    /// </summary>
    /// <typeparam name="T">Type of cached items</typeparam>
    public class CacheService<T>
    {
        private readonly ConcurrentDictionary<string, CacheItem<T>> _cache;
        private readonly TimeSpan _defaultExpiration;
        private readonly Logger _logger;

        /// <summary>
        /// Initializes a new instance of the CacheService class
        /// </summary>
        /// <param name="defaultExpiration">Default expiration time for cache items</param>
        /// <param name="logger">Logger instance for logging cache operations</param>
        public CacheService(TimeSpan defaultExpiration, Logger logger)
        {
            _cache = new ConcurrentDictionary<string, CacheItem<T>>();
            _defaultExpiration = defaultExpiration;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets a value from the cache
        /// </summary>
        /// <param name="key">Cache key</param>
        /// <returns>Cached value or default if not found/expired</returns>
        public T? Get(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                _logger.LogWarning("Attempted to get cache item with null or empty key");
                return default;
            }

            if (_cache.TryGetValue(key, out var item))
            {
                if (item.IsExpired)
                {
                    _cache.TryRemove(key, out _);
                    _logger.LogDebug($"Cache item '{key}' expired and removed");
                    return default;
                }

                _logger.LogDebug($"Cache hit for key '{key}'");
                return item.Value;
            }

            _logger.LogDebug($"Cache miss for key '{key}'");
            return default;
        }

        /// <summary>
        /// Sets a value in the cache
        /// </summary>
        /// <param name="key">Cache key</param>
        /// <param name="value">Value to cache</param>
        /// <param name="expiration">Optional expiration time (uses default if not specified)</param>
        public void Set(string key, T value, TimeSpan? expiration = null)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                _logger.LogWarning("Attempted to set cache item with null or empty key");
                return;
            }

            var expirationTime = expiration ?? _defaultExpiration;
            var cacheItem = new CacheItem<T>(value, expirationTime);

            _cache.AddOrUpdate(key, cacheItem, (k, v) => cacheItem);
            _logger.LogDebug($"Cache item '{key}' set with expiration {expirationTime}");
        }

        /// <summary>
        /// Removes a value from the cache
        /// </summary>
        /// <param name="key">Cache key</param>
        /// <returns>True if removed, false if not found</returns>
        public bool Remove(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                _logger.LogWarning("Attempted to remove cache item with null or empty key");
                return false;
            }

            var removed = _cache.TryRemove(key, out _);
            if (removed)
            {
                _logger.LogDebug($"Cache item '{key}' removed");
            }

            return removed;
        }

        /// <summary>
        /// Clears all cache items
        /// </summary>
        public void Clear()
        {
            var count = _cache.Count;
            _cache.Clear();
            _logger.LogInfo($"Cache cleared, {count} items removed");
        }

        /// <summary>
        /// Gets or sets a value using a factory function if not cached
        /// </summary>
        /// <param name="key">Cache key</param>
        /// <param name="factory">Factory function to create value if not cached</param>
        /// <param name="expiration">Optional expiration time</param>
        /// <returns>Cached or newly created value</returns>
        public async Task<T?> GetOrSetAsync(string key, Func<Task<T?>> factory, TimeSpan? expiration = null)
        {
            var cachedValue = Get(key);
            if (cachedValue != null)
            {
                return cachedValue;
            }

            var newValue = await factory();
            if (newValue != null)
            {
                Set(key, newValue, expiration);
            }

            return newValue;
        }

        /// <summary>
        /// Gets the number of items in the cache
        /// </summary>
        public int Count => _cache.Count;

        /// <summary>
        /// Gets cache statistics
        /// </summary>
        /// <returns>Cache statistics</returns>
        public CacheStatistics GetStatistics()
        {
            var totalItems = _cache.Count;
            var expiredItems = 0;

            foreach (var item in _cache.Values)
            {
                if (item.IsExpired)
                {
                    expiredItems++;
                }
            }

            return new CacheStatistics
            {
                TotalItems = totalItems,
                ExpiredItems = expiredItems,
                ActiveItems = totalItems - expiredItems
            };
        }
    }

    /// <summary>
    /// Cache item wrapper with expiration
    /// </summary>
    /// <typeparam name="T">Type of cached value</typeparam>
    internal class CacheItem<T>
    {
        public T Value { get; }
        public DateTime ExpirationTime { get; }

        public CacheItem(T value, TimeSpan expiration)
        {
            Value = value;
            ExpirationTime = DateTime.UtcNow.Add(expiration);
        }

        public bool IsExpired => DateTime.UtcNow > ExpirationTime;
    }

    /// <summary>
    /// Cache statistics
    /// </summary>
    public class CacheStatistics
    {
        /// <summary>
        /// Gets or sets the total number of items in cache
        /// </summary>
        public int TotalItems { get; set; }

        /// <summary>
        /// Gets or sets the number of expired items
        /// </summary>
        public int ExpiredItems { get; set; }

        /// <summary>
        /// Gets or sets the number of active items
        /// </summary>
        public int ActiveItems { get; set; }

        /// <summary>
        /// Returns a string representation of the cache statistics
        /// </summary>
        /// <returns>String representation</returns>
        public override string ToString()
        {
            return $"Cache Statistics: Total={TotalItems}, Active={ActiveItems}, Expired={ExpiredItems}";
        }
    }
}
