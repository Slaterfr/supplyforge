namespace SupplyForge.App.Interfaces
{
    public interface ICacheService
    {
        Task SetAsync<T>(string key, T value, DateTime expiry);
        Task<T?> GetAsync<T>(string key);
    }
}
