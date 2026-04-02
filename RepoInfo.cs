using System;
using System.Text.Json.Serialization;

namespace github_api_cache_c_;

public class RepoInfo
{
    [JsonPropertyName("name")]
    public string Name {get; set;}
    [JsonPropertyName("html_url")]
    public string Url {get; set;}
    [JsonPropertyName("private")]
    public bool IsPrivate {get; set;}
}
