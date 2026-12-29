namespace IntegrationTests;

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

    protected async Task<TokenResponse> CreateToken(string apiKey)
    {
        var req = new LoginRequest
        {
            Name = apiKey,
            APIKey = apiKey
        };

        var client = _factory.CreateClient();
        var msg = await client.PostAsJsonAsync(BaseURL + "/auth/login", req);
        return await msg.Content.ReadFromJsonAsync<TokenResponse>()
            ?? throw new ArgumentException("Invalid Login details provided.", nameof(apiKey));
    }

    protected async Task<HttpRequestMessage> CreateRequestAs(string apiKey, Func<HttpRequestMessage> requester)
    {
        TokenResponse response = await CreateToken(apiKey);
        using var req = requester();
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", response.Token);
        return req;
    }

    protected async Task<HttpRequestMessage> CreatePOSTRequestAs<T>(string apiKey, string url, T body)
        => await CreateRequestAs(apiKey, () =>
            new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(JsonSerializer.Serialize(body))
            });
    
    protected async Task<HttpRequestMessage> CreatePUTRequestAs<T>(string apiKey, string url, T body)
        => await CreateRequestAs(apiKey, () =>
            new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = new StringContent(JsonSerializer.Serialize(body))
            });
    
    protected async Task<HttpRequestMessage> CreateGETRequestAs(string apiKey, string url)
        => await CreateRequestAs(apiKey, () => new HttpRequestMessage(HttpMethod.Get, url));
    
    protected async Task<HttpRequestMessage> CreateDELETERequestAs(string apiKey, string url)
        => await CreateRequestAs(apiKey, () => new HttpRequestMessage(HttpMethod.Get, url));
}
