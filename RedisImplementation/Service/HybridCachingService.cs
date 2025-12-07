using Microsoft.Extensions.Caching.Hybrid;

namespace RedisImplementation.Service;

public class HybridCachingService(HybridCache hybridCache) : IHybridCachingService
{
    public async Task<T?> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null)
    {
        return await hybridCache.GetOrCreateAsync(key, async _ => await factory(),
            new HybridCacheEntryOptions
            {
                Expiration = expiration ?? TimeSpan.FromMinutes(10),
                LocalCacheExpiration = TimeSpan.FromMinutes(2)
            });
    }

    public async Task RemoveAsync(string key)
    {
        await hybridCache.RemoveAsync(key);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
    {
        await hybridCache.SetAsync(key, value,
            new HybridCacheEntryOptions
            {
                Expiration = expiration ?? TimeSpan.FromMinutes(10),
                LocalCacheExpiration = TimeSpan.FromMinutes(2)
            });
    }
}