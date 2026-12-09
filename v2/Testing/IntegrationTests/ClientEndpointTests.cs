namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class ClientEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string ClientsURL = "http://localhost:5041/api/clients";
    private readonly FakeAPIFactory<Program> _factory;

    public ClientEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsOKWithClients()
    {
        // Given
        HttpClient factoryClient = _factory.CreateClient();

        // When
        HttpResponseMessage response = await factoryClient.GetAsync($"{ClientsURL}");
        ICollection<ClientResponse>? client = await response.Content.ReadFromJsonAsync<ICollection<ClientResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(client);
        Assert.NotEmpty(client);
    }


    [Theory]
    [InlineData(1)]
    public async Task GetByID_Found_ReturnsOKWithClient(int id)
    {
        // Given
        HttpClient factoryClient = _factory.CreateClient();

        // When
        HttpResponseMessage response = await factoryClient.GetAsync($"{ClientsURL}/{id}");
        ClientResponse? client = await response.Content.ReadFromJsonAsync<ClientResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(client);
        Assert.Equal(id, client.ID);
    }


    [Theory]
    [InlineData(-1)]
    public async Task GetByID_NotFound_ReturnsNotFound(int id)
    {
        // Given
        HttpClient factoryClient = _factory.CreateClient();

        // When
        HttpResponseMessage response = await factoryClient.GetAsync($"{ClientsURL}/{id}");

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}