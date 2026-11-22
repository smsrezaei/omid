using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace Presentation.Middleware.RateLimiting;

public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IDistributedCache _cache;
    private readonly IConfiguration _configuration;
    public RateLimitingMiddleware(RequestDelegate next, IDistributedCache cache, IConfiguration configuration)
    {
        _next = next;
        _cache = cache;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        var rateLimitingDecorator = endpoint?.Metadata.GetMetadata<LimitRequests>();

        if (rateLimitingDecorator is null)
        {
            rateLimitingDecorator = new LimitRequests { MaxRequests = 100, TimeWindow = 1 };
            //await _next(context);
            //return;
        }

        var key = GenerateClientKey(context);
        var clientStatistics = await GetClientStatisticsByKey(key);

        //if (_configuration.GetSection("Context").Value.ToLower() != "ino"){
            if (clientStatistics != null && DateTime.UtcNow < clientStatistics.LastSuccessfulResponseTime.AddSeconds(rateLimitingDecorator.TimeWindow) && clientStatistics.NumberOfRequestsCompletedSuccessfully == rateLimitingDecorator.MaxRequests)
            {
                context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests; //(int)HttpStatusCode.BadRequest;//
                context.Response.Body = new MemoryStream(Encoding.UTF8.GetBytes("Eat Some Drink"));
                return;
            }
        //}

        await UpdateClientStatisticsStorage(key, rateLimitingDecorator.MaxRequests);
        await _next(context);
    }

    private static string GenerateClientKey(HttpContext context) => $"{context.Request.Path}/{context.Request.Method}_{context.Connection.RemoteIpAddress}";

    private async Task<ClientStatistics> GetClientStatisticsByKey(string key) => await _cache.GetCacheValueAsync<ClientStatistics>(key);

    private async Task UpdateClientStatisticsStorage(string key, int maxRequests)
    {
        var clientStat = await _cache.GetCacheValueAsync<ClientStatistics>(key);

        if (clientStat != null)
        {
            clientStat.LastSuccessfulResponseTime = DateTime.UtcNow;

            if (clientStat.NumberOfRequestsCompletedSuccessfully == maxRequests)
                clientStat.NumberOfRequestsCompletedSuccessfully = 1;

            else
                clientStat.NumberOfRequestsCompletedSuccessfully++;

            await _cache.SetCahceValueAsync<ClientStatistics>(key, clientStat);
        }
        else
        {
            var clientStatistics = new ClientStatistics
            {
                LastSuccessfulResponseTime = DateTime.UtcNow,
                NumberOfRequestsCompletedSuccessfully = 1
            };

            await _cache.SetCahceValueAsync<ClientStatistics>(key, clientStatistics);
        }

    }
}

public class ClientStatistics
{
    public DateTime LastSuccessfulResponseTime { get; set; }
    public int NumberOfRequestsCompletedSuccessfully { get; set; }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class LimitRequests : Attribute
{
    public int TimeWindow { get; set; }
    public int MaxRequests { get; set; }
}

public static class DistributedCachingExtensions
{
    public async static Task SetCahceValueAsync<T>(this IDistributedCache distributedCache, string key, T value, CancellationToken token = default(CancellationToken))
    {
        await distributedCache.SetAsync(key, value.ToByteArray(), token);
    }

    public async static Task<T> GetCacheValueAsync<T>(this IDistributedCache distributedCache, string key, CancellationToken token = default(CancellationToken)) where T : class
    {
        var result = await distributedCache.GetAsync(key, token);
        return result.FromByteArray<T>();
    }
}

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseRateLimiting(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RateLimitingMiddleware>();
    }
}

public static class Serialization
{
    public static byte[] ToByteArray(this object objectToSerialize)
    {
        if (objectToSerialize == null)
        {
            return null;
        }

        return Encoding.Default.GetBytes(JsonConvert.SerializeObject(objectToSerialize));
    }

    public static T FromByteArray<T>(this byte[] arrayToDeserialize) where T : class
    {
        if (arrayToDeserialize == null)
        {
            return default(T);
        }

        return JsonConvert.DeserializeObject<T>(Encoding.Default.GetString(arrayToDeserialize));
    }
}

//https://code-maze.com/aspnetcore-web-api-rate-limiting/