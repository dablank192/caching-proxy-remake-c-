using System.Text.Json;
using github_api_cache_c_;
using Microsoft.Extensions.Caching.Distributed;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddStackExchangeRedisCache(option =>
{
    option.Configuration= "input-redis-url-and-password-here";

    option.InstanceName= "GhRepo";
});

builder.Services.AddSingleton<APICaller>();


var app = builder.Build();


app.MapGet("/github", async (string username, APICaller api, IDistributedCache cache) =>
{

    string cacheKey = $"repo_{username}";

    var cacheData = await cache.GetStringAsync(cacheKey); //GET DATA FROM CACHE

    if (!string.IsNullOrEmpty(cacheData)) //CHECK IF CACHE DB HAVE DATA OR NOT
    {
        System.Console.WriteLine("Repo Exist");
        
        var cachedData = JsonSerializer.Deserialize<List<RepoInfo>>(cacheData); //UNPACK CACHE DATA(A LIST) TO JSON TYPE

        return cachedData;
    }
    
    System.Console.WriteLine("Calling to Github");

    var result = await api.GetData(username); //SEND REQUEST TO GITHUB

    if (!(result == null)) //CHECK IF THE DATA IF EMPTY OR NOT
    {
       var toCache = JsonSerializer.Serialize(result); //FROM OBJECT TO STRING

       var cacheOption = new DistributedCacheEntryOptions
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

        await cache.SetStringAsync(cacheKey, toCache, cacheOption); //SAVED TO CACHE
    }

    return result;

});

app.Run();

