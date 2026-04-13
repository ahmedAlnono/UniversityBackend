using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace University.Services.Cache
{
    public class RedisCacheService(IDistributedCache cache, ILogger<RedisCacheService> logger) : ICacheService
    {
        public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null)
        {
            // Try to get from Redis
            var cachedData = await cache.GetStringAsync(key);

            if (!string.IsNullOrEmpty(cachedData))
            {
                logger.LogDebug("Redis cache hit for key: {Key}", key);
                try
                {
                    var result = JsonSerializer.Deserialize<T>(cachedData);
                    if (result != null)
                    {
                        return result;
                    }
                    logger.LogWarning("Deserialized null for key: {Key}", key);
                }
                catch (System.Exception ex)
                {
                    logger.LogError(ex, "Failed to deserialize cached data for key: {Key}", key);
                    throw;
                }
            }

            logger.LogDebug("Redis cache miss for key: {Key}", key);

            // Execute factory
            var value = await factory();

            if (value != null)
            {
                // Store in Redis
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(15),
                    SlidingExpiration = TimeSpan.FromMinutes(5)
                };

                var serializedValue = JsonSerializer.Serialize(value);
                await cache.SetStringAsync(key, serializedValue, options);
                logger.LogDebug("Cached value in Redis for key: {Key}", key);
            }

            return value;
        }

        public async Task<T> GetAsync<T>(string key)
        {
            var cachedData = await cache.GetStringAsync(key);
            return string.IsNullOrEmpty(cachedData) ? default : JsonSerializer.Deserialize<T>(cachedData);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(15),
                SlidingExpiration = TimeSpan.FromMinutes(5)
            };

            var serializedValue = JsonSerializer.Serialize(value);
            await cache.SetStringAsync(key, serializedValue, options);
        }

        public async Task RemoveAsync(string key)
        {
            await cache.RemoveAsync(key);
            logger.LogDebug("Removed Redis key: {Key}", key);
        }

        public async Task RemoveByPatternAsync(string pattern)
        {
            // Note: Redis pattern removal requires a connection to Redis server
            // This is a simplified version - in production, use Redis server directly
            logger.LogWarning("Pattern removal needs Redis server connection");
            await Task.CompletedTask;
        }
    }
}