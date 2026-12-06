using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupplyForge.App.Interfaces;
using StackExchange.Redis;

public static class RedisServiceExtensions
{
    public static IServiceCollection AddRedisCache(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["RedisconnectionString"];

        var options = ConfigurationOptions.Parse(connectionString);

        options.AbortOnConnectFail = false;

        // ConnectionMultiplexer debe ser Singleton
        services.AddSingleton<IConnectionMultiplexer>(sp =>
            ConnectionMultiplexer.Connect(options));

        // Registramos nuestro servicio de caché
        services.AddScoped<ICacheService, Caching>();

        return services;
    }
}