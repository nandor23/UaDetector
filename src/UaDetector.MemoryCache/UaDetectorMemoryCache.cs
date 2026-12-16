using Microsoft.Extensions.Caching.Memory;
using UaDetector.Abstractions;

namespace UaDetector.MemoryCache;

public sealed class UaDetectorMemoryCache : IUaDetectorCache
{
    private readonly IMemoryCache _memoryCache;
    private readonly MemoryCacheEntryOptions _entryOptions;

    public UaDetectorMemoryCache(UaDetectorMemoryCacheOptions cacheOptions)
    {
        _memoryCache = new Microsoft.Extensions.Caching.Memory.MemoryCache(
            new MemoryCacheOptions
            {
                ExpirationScanFrequency = cacheOptions.ExpirationScanFrequency,
                SizeLimit = cacheOptions.MaxEntries,
                CompactionPercentage = cacheOptions.EvictionPercentage,
            }
        );

        _entryOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = cacheOptions.Expiration,
            SlidingExpiration = cacheOptions.SlidingExpiration,
        };

        if (cacheOptions.MaxEntries is not null)
        {
            _entryOptions.Size = 1;
        }
    }

    public bool TryGet<T>(string key, out T? value)
    {
        if (_memoryCache.TryGetValue(key, out value))
        {
            return true;
        }

        value = default;
        return false;
    }

    public bool Set<T>(string key, T? value)
    {
        _memoryCache.Set(key, value, _entryOptions);
        return true;
    }
}
