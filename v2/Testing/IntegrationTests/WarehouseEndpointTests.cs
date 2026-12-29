namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class WarehouseEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string WarehousesURL = "http://localhost:5041/api/warehouses";
    private readonly FakeAPIFactory<Program> _factory;

    public WarehouseEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsOKWithWarehouses()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{WarehousesURL}");
        ICollection<WarehouseResponse>? warehouse = await response.Content.ReadFromJsonAsync<ICollection<WarehouseResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(warehouse);
        Assert.NotEmpty(warehouse);
    }


    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetByID_Found_ReturnsOKWithWarehouse(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{WarehousesURL}/{id}");
        WarehouseResponse? warehouse = await response.Content.ReadFromJsonAsync<WarehouseResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(warehouse);
        Assert.Equal(id, warehouse.ID);
    }


    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetByID_NotFound_ReturnsNotFound(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{WarehousesURL}/{id}");

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetLocations_FoundWarehouseWithLocations_ReturnsLocations(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{WarehousesURL}/{id}/locations");
        ICollection<LocationResponse>? locations = await response.Content.ReadFromJsonAsync<ICollection<LocationResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(locations);
        Assert.NotEmpty(locations);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetLocations_WarehouseNotFound_ReturnsNotFoundWithError(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{WarehousesURL}/{id}/locations");
        string? error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(error);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000002")]
    public async Task GetLocations_NoLocations_ReturnsNoContent(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{WarehousesURL}/{id}/locations");

        // Then
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}