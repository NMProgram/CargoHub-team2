namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class AuthEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string AuthURL = "http://localhost:5041/api/auth";
    private readonly FakeAPIFactory<Program> _factory;

    private static LoginRequest BaseLoginRequest(string apiKey) => new LoginRequest
    {
        Name = "TestUser",
        APIKey = apiKey
    };

    public AuthEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_Success_ReturnsOKWithToken()
    {
        // Setup
        LoginRequest req = BaseLoginRequest("Testing");
        
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(AuthURL + "/login", req);
        TokenResponse? value = await response.Content.ReadFromJsonAsync<TokenResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(value);
        Assert.NotEmpty(value.Token);
    }

    [Theory]
    [InlineData("testing")]
    [InlineData("Testing!")]
    public async Task Login_Failure_ReturnsUnauthorizedWithError(string apiKey)
    {
        // Setup
        LoginRequest req = BaseLoginRequest(apiKey);
        
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(AuthURL + "/login", req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.NotEmpty(err);
    }
}