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
    [InlineData(1)]
    public async Task GetByID_Found_ReturnsOKWithWarehouse(int id)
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
    [InlineData(-1)]
    public async Task GetByID_NotFound_ReturnsNotFound(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{WarehousesURL}/{id}");

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}