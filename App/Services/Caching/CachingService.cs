using System.Diagnostics;
using System.Text.Json;
using StackExchange.Redis;
using SupplyForge.App.Interfaces;
using SupplyForge.App.DTOs;

public class Caching : ICacheService
{
    public readonly IConnectionMultiplexer _redis;

    public Caching(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task SetAsync<T>(string key, T value, DateTime expiry)
    {
        var db = _redis.GetDatabase();
        var jsonData = JsonSerializer.Serialize(value);
        expiry = DateTime.UtcNow.AddMinutes(5); // Default expiry time of 1 hour

        await db.StringSetAsync(key, jsonData, expiry);
        Console.WriteLine($"Cached data for key: {key} with expiry: {expiry}");
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        var db = _redis.GetDatabase();
        Console.WriteLine($"Attempting to retrieve data for key: {key}");
        var data = await db.StringGetAsync(key);
        

        if (data.HasValue)
        {
            Console.WriteLine($"Retrieved data for key: {key}: {data}");
            var result = JsonSerializer.Deserialize<T>((string)data);
            return result;
        }
        else
        {
            Console.WriteLine($"No data found for key: {key}");
            return default(T);
        }
      
    }
}