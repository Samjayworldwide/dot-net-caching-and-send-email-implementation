namespace RedisImplementation.Service;

public interface IHybridCachingService
{
    Task<T?> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null);

    Task RemoveAsync(string key);

    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);
}
