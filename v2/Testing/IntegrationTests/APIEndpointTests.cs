namespace IntegrationTests;

using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

using API;
using API.DTOs;

public abstract class APIEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    protected FakeAPIFactory<Program> _factory;

    protected const string BaseURL = "http://localhost:5041/api";
    protected string ResourceURL => $"{BaseURL}/{Resource}";
    protected string BaseURI(params object[] resources) => ResourceURL + '/' + string.Join('/', resources);

    protected APIEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    protected abstract string Resource { get; }

    protected async Task<TokenResponse> CreateToken(HttpClient client, string apiKey)
    {
        var req = new LoginRequest
        {
            Name = apiKey,
            APIKey = apiKey
        };

        var msg = await client.PostAsJsonAsync(BaseURL + "/auth/login", req);
        return await msg.Content.ReadFromJsonAsync<TokenResponse>()
            ?? throw new ArgumentException("Invalid Login details provided.", nameof(apiKey));
    }

    protected async Task<HttpResponseMessage> CreateRequestAs(string apiKey, Func<HttpRequestMessage> requester)
    {
        using var client = _factory.CreateClient();

        TokenResponse response = await CreateToken(client, apiKey);

        using var req = requester();

        req.Content?.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", response.Token);

        return await client.SendAsync(req);
    }

    protected async Task<HttpResponseMessage> PostAs<T>(string apiKey, string url, T body)
        => await CreateRequestAs(apiKey, () =>
            new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(JsonSerializer.Serialize(body)),
            });
    
    protected async Task<HttpResponseMessage> PutAs<T>(string apiKey, string url, T body)
        => await CreateRequestAs(apiKey, () =>
            new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = new StringContent(JsonSerializer.Serialize(body))
            });
    
    protected async Task<HttpResponseMessage> GetAs(string apiKey, string url)
        => await CreateRequestAs(apiKey, () => new HttpRequestMessage(HttpMethod.Get, url));
    
    protected async Task<HttpResponseMessage> DeleteAs(string apiKey, string url)
        => await CreateRequestAs(apiKey, () => new HttpRequestMessage(HttpMethod.Delete, url));
}
