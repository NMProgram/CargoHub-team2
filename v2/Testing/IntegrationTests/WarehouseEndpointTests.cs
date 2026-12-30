namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;
using System.Runtime.InteropServices;

using API;
using API.DTOs;

public class WarehouseEndpointTests : APIEndpointTests
{
    protected override string Resource => "warehouses";

    public static TheoryData<string> ForbiddenRoles => new() {
        {"Dashboard User"},
        {"Order Picker"},
        {"Smartglass Reader"},
        {"Shipping Station User"},
        {"Receiving Station User"}
    };

    public WarehouseEndpointTests(FakeAPIFactory<Program> factory) : base(factory) { }

    [Fact]
    public async Task GetAll_NoAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync(ResourceURL);

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsOKWithWarehouses()
    {
        // Given
        HttpResponseMessage response = await GetAs("Dashboard User", ResourceURL);

        // When
        ICollection<WarehouseResponse>? warehouse = await response.Content.ReadFromJsonAsync<ICollection<WarehouseResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(warehouse);
        Assert.NotEmpty(warehouse);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetByID_InvalidAuth_ReturnsUnauthorized(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync(BaseURI(id));

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetByID_Found_ReturnsOKWithWarehouse(Guid id)
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));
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
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetLocations_InvalidAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync(BaseURI(default(Guid), "locations"));

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetLocations_FoundWarehouseWithLocations_ReturnsLocations(Guid id)
    {
        // Given
        await _factory.ResetDatabase();

        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id, "locations"));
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
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id, "locations"));
        string? error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(error);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000002")]
    public async Task GetLocations_NoLocations_ReturnsNoContent(Guid id)
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id, "locations"));

        // Then
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ForbiddenRoles))]
    public async Task Create_NoPermission_ReturnsForbidden(string user)
    {
        // When
        HttpResponseMessage response = await PostAs(user, ResourceURL, default(WarehouseRequest));

        // Then
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Create_InvalidAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();
        WarehouseRequest req = new WarehouseRequest
        {
            Name = "XXXX",
            Code = "XXX-XXX",
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000000")
        };

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(ResourceURL, req);

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_Success_ReturnsCreated()
    {
        // Setup
        await _factory.ResetDatabase();
        WarehouseRequest req = new WarehouseRequest
        {
            Name = "Name2",
            Code = "XXX-XXX",
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000003"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001")
        };

        // When
        HttpResponseMessage response = await PostAs("Facility Manager", ResourceURL, req);
        WarehouseResponse? added = await response.Content.ReadFromJsonAsync<WarehouseResponse>();

        // Then
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(added);
        Assert.Equal(req.Name, added.Name);
    }

    [Theory]
    [InlineData("Named", "InvalidCode", "00000000-0000-0000-0000-000000000003", "00000000-0000-0000-0000-000000000001")] // invalid code
    [InlineData("Named", "XXX-XXX", "00000000-0000-0000-0000-000000000003", "00000000-0000-0000-0000-000000000000")] // invalid contact
    [InlineData("Named", "XXX-XXX", "00000000-0000-0000-0000-000000000000", "00000000-0000-0000-0000-000000000001")] // invalid address
    public async Task Create_LogicError_ReturnsBadRequest(string name, string code, Guid addressID, Guid contactID)
    {
        // Setup
        await _factory.ResetDatabase();
        WarehouseRequest req = new WarehouseRequest
        {
            Name = name,
            Code = code,
            AddressID = addressID,
            ContactID = contactID
        };

        // When
        HttpResponseMessage response = await PostAs("Facility Manager", ResourceURL, req);
        string? error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(error);
    }

    [Theory]
    [InlineData("Jumbo Rotterdam", "00000000-0000-0000-0000-000000000003", "00000000-0000-0000-0000-000000000001")] // duplicate name
    [InlineData("Named", "00000000-0000-0000-0000-000000000001", "00000000-0000-0000-0000-000000000001")] // duplicate address
    public async Task Create_ConflictError_ReturnsConflict(string name, Guid addressID, Guid contactID)
    {
        // Setup
        await _factory.ResetDatabase();
        WarehouseRequest req = new WarehouseRequest
        {
            Name = name,
            Code = "XXX-XXX",
            AddressID = addressID,
            ContactID = contactID
        };

        // When
        HttpResponseMessage response = await PostAs("Facility Manager", ResourceURL, req);
        string? error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.NotNull(error);
    }

    [Theory]
    [MemberData(nameof(ForbiddenRoles))]
    public async Task Update_NoPermission_ReturnsForbidden(string user)
    {
        // When
        HttpResponseMessage response = await PutAs(user, BaseURI(default(Guid)), default(WarehouseRequest));

        // Then
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Update_InvalidAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();
        WarehouseRequest req = new WarehouseRequest
        {
            Name = "XXXX",
            Code = "XXX-XXX",
            AddressID = default,
            ContactID = default
        };

        // When
        HttpResponseMessage response = await client.PutAsJsonAsync(BaseURI(default(Guid)), req);

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Update_Success_ReturnsCreated()
    {
        // Setup
        Guid id = Guid.Parse("00000000-0000-0000-0000-000000000005");
        await _factory.ResetDatabase();
        WarehouseRequest req = new WarehouseRequest
        {
            Name = "Name",
            Code = "XXX-XXX",
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000003"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001")
        };

        // When
        HttpResponseMessage response = await PutAs("Facility Manager", BaseURI(id), req);
        WarehouseResponse? updated = await response.Content.ReadFromJsonAsync<WarehouseResponse>();

        // Then
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(updated);
        Assert.Equal(req.Name, updated.Name);
    }

    [Fact]
    public async Task Update_ExistingSuccessful_ReturnsUpdatedWarehouse()
    {
        // Setup
        Guid id = Guid.Parse("00000000-0000-0000-0000-000000000001");
        await _factory.ResetDatabase();
        WarehouseRequest req = new WarehouseRequest
        {
            Name = "Name",
            Code = "XXX-XXX",
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000003"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001")
        };

        // When
        HttpResponseMessage oldResponse = await GetAs("Dashboard User", BaseURI(id));
        WarehouseResponse? oldWarehouse = await oldResponse.Content.ReadFromJsonAsync<WarehouseResponse>();

        HttpResponseMessage response = await PutAs("Facility Manager", BaseURI(id), req);
        WarehouseResponse? updated = await response.Content.ReadFromJsonAsync<WarehouseResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(updated);
        Assert.NotEqual(oldWarehouse, updated);
        Assert.Equal(req.Name, updated.Name);
    }

    [Fact]
    public async Task Update_InvalidName_ReturnsBadRequest()
    {
        // Setup
        Guid id = Guid.Parse("00000000-0000-0000-0000-000000000001");
        await _factory.ResetDatabase();
        WarehouseRequest req = new WarehouseRequest
        {
            Name = "",
            Code = "XXX-XXX",
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000003"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001")
        };

        // When
        HttpResponseMessage response = await PutAs("Facility Manager", BaseURI(id), req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotEmpty(err);
    }

    [Fact]
    public async Task Update_ConflictingAddress_ReturnsConflict()
    {
        // Setup
        Guid id = Guid.Parse("00000000-0000-0000-0000-000000000001");
        await _factory.ResetDatabase();
        WarehouseRequest req = new WarehouseRequest
        {
            Name = "Name",
            Code = "XXX-XXX",
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001")
        };

        // When
        HttpResponseMessage response = await PutAs("Facility Manager", BaseURI(id), req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.NotEmpty(err);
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
    public async Task Delete_WhenFound_RemovesWarehouseAndReturnsNoContent(Guid id)
    {
        // Setup
        await _factory.ResetDatabase();

        // When
        HttpResponseMessage response = await DeleteAs("Facility Manager", BaseURI(id));
        HttpResponseMessage removed = await GetAs("Dashboard User", BaseURI(id));
        string? err = await removed.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removed.StatusCode);
        Assert.NotEmpty(err);
    }

    [Fact]
    public async Task Delete_NotFound_ReturnsNotFound()
    {
        // Setup
        await _factory.ResetDatabase();
        Guid id = Guid.Parse("00000000-0000-0000-0000-000000000000");

        // When
        HttpResponseMessage response = await DeleteAs("Facility Manager", BaseURI(id));
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(err);
    }
}