namespace IntegrationTests;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class LocationEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string LocationsURL = "http://localhost:5041/api/locations";
    private readonly FakeAPIFactory<Program> _factory;

    public LocationEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsOKWithLocations()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{LocationsURL}");
        ICollection<LocationResponse>? location = await response.Content.ReadFromJsonAsync<ICollection<LocationResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(location);
        Assert.NotEmpty(location);
    }


    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetByID_Found_ReturnsOKWithLocation(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{LocationsURL}/{id}");
        LocationResponse? location = await response.Content.ReadFromJsonAsync<LocationResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(location);
        Assert.Equal(id, location.ID);
    }


    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetByID_NotFound_ReturnsNotFound(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{LocationsURL}/{id}");

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task Create_ValidLocation_ReturnsCreatedWithLocation(Guid warehouseID)
    {
        // Given
        await _factory.ResetDatabase();
        HttpClient client = _factory.CreateClient();
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Zone A Aisle 2 Rack 99 Bin 500",
            Code = "XXX-ZOA-A2-R99-B500"
        };

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(LocationsURL, req);
        Uri? location = response.Headers.Location;
        HttpResponseMessage found = await client.GetAsync(location?.AbsolutePath);
        LocationResponse? result = await found.Content.ReadFromJsonAsync<LocationResponse>();

        // Then
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        Assert.NotNull(location);
        Assert.NotNull(result);
        Assert.Equal(req.Code, result.Code);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task Create_WarehouseNotFound_ReturnsBadRequest(Guid warehouseID)
    {
        // Given
        await _factory.ResetDatabase();
        HttpClient client = _factory.CreateClient();
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Zone A Aisle 2 Rack 99 Bin 500",
            Code = "XXX-ZOA-A2-R99-B500"
        };

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(LocationsURL, req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotEmpty(err);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task Create_InvalidCode_ReturnsBadRequest(Guid warehouseID)
    {
        // Given
        await _factory.ResetDatabase();
        HttpClient client = _factory.CreateClient();
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Zone A Aisle 2 Rack 99 Bin 500",
            Code = "XX1-ZO!-AC-R9K-B50c"
        };

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(LocationsURL, req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotEmpty(err);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task Create_DuplicateCode_ReturnsConflict(Guid warehouseID)
    {
        // Given
        await _factory.ResetDatabase();
        HttpClient client = _factory.CreateClient();
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Zone A Aisle 2 Rack 99 Bin 500",
            Code = "VGH-AMB-B12-R6-B7"
        };

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(LocationsURL, req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.NotEmpty(err);
    }
}