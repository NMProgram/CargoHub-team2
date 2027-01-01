namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;
using API.Errors;

public class ClientEndpointTests : APIEndpointTests
{
    protected override string Resource => "clients";

    public ClientEndpointTests(FakeAPIFactory<Program> factory) : base(factory) { }

    [Fact]
    public async Task GetAll_InvalidAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync(ResourceURL);

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsOKWithClients()
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", ResourceURL);
        ICollection<ClientResponse>? client = await response.Content.ReadFromJsonAsync<ICollection<ClientResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(client);
        Assert.NotEmpty(client);
    }

    [Fact]
    public async Task GetByID_InvalidAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync(BaseURI(default(Guid)));

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetByID_Found_ReturnsOKWithClient(Guid id)
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));
        ClientResponse? client = await response.Content.ReadFromJsonAsync<ClientResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(client);
        Assert.Equal(id, client.ID);
    }


    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetByID_NotFound_ReturnsNotFound(Guid id)
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_InvalidAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(ResourceURL, default(ClientRequest));

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_NoPermission_ReturnsForbidden()
    {
        // When
        HttpResponseMessage response = await PostAs("Dashboard User", ResourceURL, default(ClientRequest));

        // Then
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Create_ValidClient_ReturnsCreatedWithLocationHeader()
    {
        // Given
        await _factory.ResetDatabase();
        ClientRequest req = new ClientRequest
        {
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Some Valid Name 123"
        };

        // When
        HttpResponseMessage response = await PostAs("Shipping Station User", ResourceURL, req);
        string? location = response.Headers.Location?.AbsolutePath;

        // Then
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(location);

        // When
        HttpResponseMessage found = await GetAs("Dashboard User", location);
        var client = await found.Content.ReadFromJsonAsync<ClientResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        Assert.NotNull(client);
        Assert.Equal(req.Name, client.Name);
    }

    [Fact]
    public async Task Create_AddressNotFound_ReturnsNotFound()
    {
        // Given
        ClientRequest req = new ClientRequest
        {
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Some Valid Name 123"
        };

        // When
        HttpResponseMessage response = await PostAs("Shipping Station User", ResourceURL, req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(err);
    }

    [Fact]
    public async Task Create_AddressInUse_ReturnsConflict()
    {
        // Given
        ClientRequest req = new ClientRequest
        {
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Some Valid Name 123"
        };

        // When
        HttpResponseMessage response = await PostAs("Shipping Station User", ResourceURL, req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.NotEmpty(err);
    }

    [Fact]
    public async Task Create_InvalidName_ReturnsBadRequest()
    {
        // Given
        ClientRequest req = new ClientRequest
        {
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "xxx"
        };

        // When
        HttpResponseMessage response = await PostAs("Shipping Station User", ResourceURL, req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotEmpty(err);
    }
}