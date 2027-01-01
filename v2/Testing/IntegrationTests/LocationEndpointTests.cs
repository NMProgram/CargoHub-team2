namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class LocationEndpointTests : APIEndpointTests
{
    protected override string Resource => "locations";

    public static TheoryData<string> ForbiddenRoles => new() {
        {"Dashboard User"},
        {"Order Picker"},
        {"Smartglass Reader"},
        {"Shipping Station User"},
        {"Receiving Station User"}
    };

    public LocationEndpointTests(FakeAPIFactory<Program> factory) : base(factory) { }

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
    public async Task GetAll_ReturnsOKWithLocations()
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", ResourceURL);
        ICollection<LocationResponse>? location = await response.Content.ReadFromJsonAsync<ICollection<LocationResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(location);
        Assert.NotEmpty(location);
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
    public async Task GetByID_Found_ReturnsOKWithLocation(Guid id)
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));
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
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ForbiddenRoles))]
    public async Task Create_NoPermission_ReturnsForbidden(string user)
    {
        // When
        HttpResponseMessage response = await PostAs(user, ResourceURL, default(LocationRequest));

        // Then
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Create_InvalidAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(ResourceURL, default(LocationRequest));

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task Create_ValidLocation_ReturnsCreatedWithLocation(Guid warehouseID)
    {
        // Given
        await _factory.ResetDatabase();
        _ = _factory.CreateClient();
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Zone A Aisle 2 Rack 99 Bin 500",
            Code = "XXX-ZOA-A2-R99-B500"
        };

        // When
        HttpResponseMessage response = await PostAs("Facility Manager", ResourceURL, req);
        Uri? location = response.Headers.Location;
        HttpResponseMessage found = await GetAs("Dashboard User", location?.AbsolutePath!);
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
    public async Task Create_WarehouseNotFound_ReturnsNotFound(Guid warehouseID)
    {
        // Given
        await _factory.ResetDatabase();
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Zone A Aisle 2 Rack 99 Bin 500",
            Code = "XXX-ZOA-A2-R99-B500"
        };

        // When
        HttpResponseMessage response = await PostAs("Facility Manager", ResourceURL, req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(err);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task Create_InvalidCode_ReturnsBadRequest(Guid warehouseID)
    {
        // Given
        await _factory.ResetDatabase();
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Zone A Aisle 2 Rack 99 Bin 500",
            Code = "XX1-ZO!-AC-R9K-B50c"
        };

        // When
        HttpResponseMessage response = await PostAs("Facility Manager", ResourceURL, req);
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
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Zone A Aisle 2 Rack 99 Bin 500",
            Code = "VGH-AMB-B12-R6-B7"
        };

        // When
        HttpResponseMessage response = await PostAs("Facility Manager", ResourceURL, req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.NotEmpty(err);
    }

    [Theory]
    [MemberData(nameof(ForbiddenRoles))]
    public async Task Update_NoPermission_ReturnsForbidden(string user)
    {
        // When
        HttpResponseMessage response = await PutAs(user, BaseURI(default(Guid)), default(LocationRequest));

        // Then
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Update_InvalidAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PutAsJsonAsync(BaseURI(default(Guid)), default(LocationRequest));

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000009999", "00000000-0000-0000-0000-000000000001")]
    public async Task Update_NewLocation_ReturnsCreated(Guid id, Guid warehouseID)
    {
        // Given
        await _factory.ResetDatabase();
        _ = _factory.CreateClient();
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Zone X Aisle 0 Rack 0 Bin 0",
            Code = "XXX-XXX-X0-X0-X0"
        };

        // When
        HttpResponseMessage response = await PutAs("Facility Manager", BaseURI(id), req);
        HttpResponseMessage found = await GetAs("Dashboard User", response.Headers.Location!.AbsolutePath);

        // Then
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, found.StatusCode);

        LocationResponse? newLocation = await found.Content.ReadFromJsonAsync<LocationResponse>();

        Assert.NotNull(newLocation);
        Assert.Equal(req.Code, newLocation.Code);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001", "00000000-0000-0000-0000-000000000001")]
    public async Task Update_OldValidLocation_ReturnsOK(Guid id, Guid warehouseID)
    {
        // Given
        await _factory.ResetDatabase();
        _ = _factory.CreateClient();
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Zone X Aisle 0 Rack 0 Bin 0",
            Code = "XXX-XXX-X0-X0-X0"
        };

        // When
        HttpResponseMessage original = await GetAs("Dashboard User", BaseURI(id));

        HttpResponseMessage response = await PutAs("Facility Manager", BaseURI(id), req);

        HttpResponseMessage updated = await GetAs("Dashboard User", BaseURI(id));

        LocationResponse? oldLocation = await original.Content.ReadFromJsonAsync<LocationResponse>();

        LocationResponse? newLocation = await updated.Content.ReadFromJsonAsync<LocationResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(newLocation);
        Assert.NotNull(oldLocation);
        Assert.NotEqual(oldLocation.Code, newLocation.Code);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001", "00000000-0000-0000-0000-000000000001")]
    public async Task Update_WithInvalidName_ReturnsBadRequest(Guid id, Guid warehouseID)
    {
        // Given
        await _factory.ResetDatabase();
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Some name",
            Code = "XAX-XAX-X0-A0-X0"
        };

        // When
        HttpResponseMessage fail = await PutAs("Facility Manager", BaseURI(id), req);
        string? err = await fail.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.BadRequest, fail.StatusCode);
        Assert.NotNull(err);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001", "00000000-0000-0000-0000-000000000001")]
    public async Task Update_WithDuplicateCode_ReturnsConflict(Guid id, Guid warehouseID)
    {
        // Given
        await _factory.ResetDatabase();
        LocationRequest req = new LocationRequest
        {
            WarehouseID = warehouseID,
            Name = "Zone X Aisle 0 Rack 0 Bin 0",
            Code = "VGH-AMB-B12-R6-B7"
        };

        // When
        HttpResponseMessage fail = await PutAs("Facility Manager", BaseURI(id), req);
        string? err = await fail.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.Conflict, fail.StatusCode);
        Assert.NotNull(err);
    }

    [Theory]
    [MemberData(nameof(ForbiddenRoles))]
    public async Task Delete_NoPermission_ReturnsForbidden(string user)
    {
        // When
        HttpResponseMessage response = await DeleteAs(user, BaseURI(default(Guid)));

        // Then
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_InvalidAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.DeleteAsync(BaseURI(default(Guid)));

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task Delete_Found_DeletesLocationAndReturnsNoContent(Guid id)
    {
        // Given
        await _factory.ResetDatabase();
        _ = _factory.CreateClient();

        // When
        HttpResponseMessage exists = await GetAs("Dashboard User", BaseURI(id));
        HttpResponseMessage delete = await DeleteAs("Facility Manager", BaseURI(id));
        HttpResponseMessage noLongerExists = await GetAs("Dashboard User", BaseURI(id));
        string? err = await noLongerExists.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.OK, exists.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noLongerExists.StatusCode);
        Assert.NotEmpty(err);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task Delete_NotFound_DeletesLocationAndReturnsNoContent(Guid id)
    {
        // Given
        await _factory.ResetDatabase();
        _ = _factory.CreateClient();

        // When
        HttpResponseMessage doesNotExist = await GetAs("Dashboard User", BaseURI(id));
        HttpResponseMessage fail = await DeleteAs("Facility Manager", BaseURI(id));
        string? err = await fail.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, doesNotExist.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, fail.StatusCode);
        Assert.NotEmpty(err);
    }
}