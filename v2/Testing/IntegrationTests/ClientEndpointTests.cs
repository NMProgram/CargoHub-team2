namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class ClientEndpointTests : APIEndpointTests
{
    protected override string Resource => "clients";

    public ClientEndpointTests(FakeAPIFactory<Program> factory) : base(factory) { }

    [Fact]
    public async Task GetAll_ReturnsOKWithClients()
    {
        // Given
        HttpClient factoryClient = _factory.CreateClient();

        // When
        HttpResponseMessage response = await factoryClient.GetAsync(ResourceURL);
        ICollection<ClientResponse>? client = await response.Content.ReadFromJsonAsync<ICollection<ClientResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(client);
        Assert.NotEmpty(client);
    }


    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetByID_Found_ReturnsOKWithClient(Guid id)
    {
        // Given
        HttpClient factoryClient = _factory.CreateClient();

        // When
        HttpResponseMessage response = await factoryClient.GetAsync(BaseURI(id));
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
        // Given
        HttpClient factoryClient = _factory.CreateClient();

        // When
        HttpResponseMessage response = await factoryClient.GetAsync(BaseURI(id));

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}