using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading.Tasks;

namespace University.Services.Cache
{
    public interface ICacheService
    {
        Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null);
        Task<T> GetAsync<T>(string key);
        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);
        Task RemoveAsync(string key);
        Task RemoveByPatternAsync(string pattern);
    }

    public class MemoryCacheService(
        ILogger<MemoryCacheService> logger,
         IMemoryCache cache) : ICacheService
    {

        public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null)
        {
            // Try to get from cache
            if (cache.TryGetValue(key, out T? cachedValue))
            {
                logger.LogDebug("Cache hit for key: {Key}", key);
                return cachedValue?? throw new Exception("null value");
            }

            logger.LogDebug("Cache miss for key: {Key}, executing factory", key);
            
            // Execute factory to get data
            var value = await factory();
            
            // Store in cache
            if (value != null)
            {
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(15),
                    SlidingExpiration = TimeSpan.FromMinutes(5),
                    Priority = CacheItemPriority.Normal
                };
                
                cache.Set(key, value, cacheOptions);
                logger.LogDebug("Cached value for key: {Key}", key);
            }
            
            return value;
        }

        public async Task<T> GetAsync<T>(string key)
        {
            cache.TryGetValue(key, out T? value);
            return value??throw new Exception("null value");
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(15),
                SlidingExpiration = TimeSpan.FromMinutes(5)
            };
            
            cache.Set(key, value, cacheOptions);
        }

        public async Task RemoveAsync(string key)
        {
            cache.Remove(key);
            logger.LogDebug("Removed cache key: {Key}", key);
        }

        public async Task RemoveByPatternAsync(string pattern)
        {
            logger.LogWarning("Pattern removal not supported in memory cache");
            await Task.CompletedTask;
        }
    }
}