namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class AuthEndpointTests : APIEndpointTests
{
    protected override string Resource => "auth";
    private static LoginRequest BaseLoginRequest(string apiKey) => new LoginRequest
    {
        Name = apiKey,
        APIKey = apiKey
    };

    public AuthEndpointTests(FakeAPIFactory<Program> factory) : base(factory) { }

    [Fact]
    public async Task Login_Success_ReturnsOKWithToken()
    {
        // Setup
        LoginRequest req = BaseLoginRequest("Dashboard User");
        
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(BaseURI("login"), req);
        TokenResponse? value = await response.Content.ReadFromJsonAsync<TokenResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(value);
        Assert.NotEmpty(value.Token);
    }

    [Theory]
    [InlineData("dashboarduser")]
    [InlineData("Dashboard User!")]
    public async Task Login_Failure_ReturnsUnauthorizedWithError(string apiKey)
    {
        // Setup
        LoginRequest req = BaseLoginRequest(apiKey);
        
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(BaseURI("login"), req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.NotEmpty(err);
    }
}