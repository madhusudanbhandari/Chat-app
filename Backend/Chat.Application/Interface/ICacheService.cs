namespace Chat.Application.Interface;

public interface ICacheService
{
    public Task<T?> GetAsync<T>(string key,CancellationToken cancellationToken=default);
    public Task SetAsync<T>(string key, T value, TimeSpan Expiration, CancellationToken cancellationToken=default);
    Task RemoveAsync(string key,CancellationToken cancellationToken=default);
}