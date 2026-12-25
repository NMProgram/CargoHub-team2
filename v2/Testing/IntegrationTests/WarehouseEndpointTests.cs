namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;
using API.Errors;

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
        await _factory.ResetDatabase();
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


        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(WarehousesURL, req);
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


        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(WarehousesURL, req);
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


        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PostAsJsonAsync(WarehousesURL, req);
        string? error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.NotNull(error);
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

        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PutAsJsonAsync($"{WarehousesURL}/{id}", req);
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

        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage oldResponse = await client.GetAsync($"{WarehousesURL}/{id}");
        WarehouseResponse? oldWarehouse = await oldResponse.Content.ReadFromJsonAsync<WarehouseResponse>();

        HttpResponseMessage response = await client.PutAsJsonAsync($"{WarehousesURL}/{id}", req);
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

        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PutAsJsonAsync($"{WarehousesURL}/{id}", req);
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

        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.PutAsJsonAsync($"{WarehousesURL}/{id}", req);
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.NotEmpty(err);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task Delete_WhenFound_RemovesWarehouseAndReturnsNoContent(Guid id)
    {
        // Setup
        await _factory.ResetDatabase();

        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.DeleteAsync($"{WarehousesURL}/{id}");
        HttpResponseMessage removed = await client.GetAsync($"{WarehousesURL}/{id}");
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

        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.DeleteAsync($"{WarehousesURL}/{id}");
        string? err = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(err);
    }
}