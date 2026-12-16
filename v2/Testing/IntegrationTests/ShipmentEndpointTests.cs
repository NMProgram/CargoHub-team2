namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class ShipmentEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string ShipmentsURL = "http://localhost:5041/api/shipments";
    private readonly FakeAPIFactory<Program> _factory;

    public ShipmentEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsOKWithShipments()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{ShipmentsURL}");
        ICollection<ShipmentResponse>? shipment = await response.Content.ReadFromJsonAsync<ICollection<ShipmentResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(shipment);
        Assert.NotEmpty(shipment);
    }


    [Theory]
    [InlineData(1)]
    public async Task GetByID_Found_ReturnsOKWithShipment(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{ShipmentsURL}/{id}");
        ShipmentResponse? shipment = await response.Content.ReadFromJsonAsync<ShipmentResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(shipment);
        Assert.Equal(id, shipment.ID);
    }


    [Theory]
    [InlineData(-1)]
    public async Task GetByID_NotFound_ReturnsNotFound(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{ShipmentsURL}/{id}");

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}