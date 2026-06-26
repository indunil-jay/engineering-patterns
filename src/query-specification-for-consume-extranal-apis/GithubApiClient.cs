using System.Text.Json;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;

namespace query_specification_for_consume_extranal_apis;

public class GithubApiClient
{
    private readonly HttpClient _httpClient;
    
    public GithubApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public void setToken(string token)
    {
        // Normalize token by removing common authentication scheme prefixes if present
        if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            token = token.Substring(7).Trim();
        }
        else if (token.StartsWith("token ", StringComparison.OrdinalIgnoreCase))
        {
            token = token.Substring(6).Trim();
        }
        else
        {
            token = token.Trim();
        }

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async IAsyncEnumerable<Repo> QueryReposAsync(RepoQuery query,CancellationToken cancellationToken)
    {
        int reposPerPage = 10;
        var page = 1;

        while (true)
        {
            var url = $"https://api.github.com/search/repositories?" +
                      $"{(query.HasQuery ? query.QueryClause + "&" : string.Empty)}" +
                      $"{(query.HasSortOrder ? $"{query.SortClause}&{query.OrderClause}&" : string.Empty)}" +
                      $"page={page}&per_page={reposPerPage}";
          
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.UserAgent.Add(new ProductInfoHeaderValue("RepoSearchAgent", "1.0"));
            
            var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            using var json = JsonDocument.Parse(content);
            
            if (!json.RootElement.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array)
            {
                break;
            }

            var itemCount = 0;
            foreach (var item in items.EnumerateArray())
            {
                cancellationToken.ThrowIfCancellationRequested();
                itemCount++;
                
                var owner = item.GetProperty("owner").GetProperty("login").GetString() ?? string.Empty;
                var name = item.GetProperty("name").GetString() ?? string.Empty;
                var language = item.TryGetProperty("language", out var langProp) ? langProp.GetString() : null;
                
                DateTime lastModified = DateTime.MinValue;
                if (item.TryGetProperty("updated_at", out var updatedProp) && updatedProp.GetString() is { } updatedAtStr)
                {
                    DateTime.TryParse(updatedAtStr, out lastModified);
                }
                
                var starsCount = item.TryGetProperty("stargazers_count", out var starsProp) ? starsProp.GetInt32() : 0;
                var forksCount = item.TryGetProperty("forks_count", out var forksProp) ? forksProp.GetInt32() : 0;

                yield return new Repo
                {
                    Name = name,
                    Owner = owner,
                    Language = language,
                    LastModified = lastModified,
                    StarsCount = starsCount,
                    ForksCount = forksCount
                };
            }

            if (itemCount == 0)
            {
                break;
            }
                    
            page++;
        }
    }
}