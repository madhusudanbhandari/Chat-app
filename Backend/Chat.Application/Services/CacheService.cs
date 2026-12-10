using System.Text.Json;
using Chat.Application.Interface;
using Microsoft.Extensions.Caching.Distributed;

namespace Chat.Application.Service;

public class CacheService : ICacheService
{
     private readonly IDistributedCache _cache;
     private static readonly JsonSerializerOptions jsonOptions=new(JsonSerializerDefaults.Web);

     public CacheService(IDistributedCache cache)
    {
        _cache=cache;
    }

    public async Task<T?> GetAsync<T>(
        string key,
        CancellationToken cancellationToken=default
    )
    {
        var cachedData=await _cache.GetStringAsync(key,cancellationToken);

        if(cachedData==null)
            return default;
        
        return JsonSerializer.Deserialize<T>(cachedData,jsonOptions);

    }

    public async Task SetAsync<T>(string key,T value,TimeSpan expiration,CancellationToken cancellationToken = default)
    {
        var serializedData=JsonSerializer.Serialize(value,jsonOptions);

        var options= new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow=expiration
        };

        await _cache.SetStringAsync(key,serializedData,options,cancellationToken);
    }


    public async Task RemoveAsync(string key,CancellationToken cancellationToken = default)
    {
        await _cache.RemoveAsync(key,cancellationToken);
    }
}