using System;
using System.Text.Json;

namespace github_api_cache_c_;

public class APICaller
{
    private readonly static HttpClient client = new();

    public async Task<List<RepoInfo>> GetData (string username)
    {
        string apiUrl = $"https://api.github.com/users/{username}/repos";

        var request = new HttpRequestMessage(HttpMethod.Get, apiUrl);

        request.Headers.Add("User-Agent", "local");
        
        HttpResponseMessage response = await client.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            System.Console.WriteLine($"Error: {response.StatusCode}");

            return new List<RepoInfo>();
        }

        string responseBody = await response.Content.ReadAsStringAsync();

        List<RepoInfo> jsonResponse = JsonSerializer.Deserialize<List<RepoInfo>>(responseBody);

        System.Console.WriteLine("Success");

        return jsonResponse;
    }

}
