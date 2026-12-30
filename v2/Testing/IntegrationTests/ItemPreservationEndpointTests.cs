namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class ItemPreservationEndpointTests : APIEndpointTests
{
    protected override string Resource => "preservations";
    public ItemPreservationEndpointTests(FakeAPIFactory<Program> factory) : base(factory) { }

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
    public async Task GetAll_ReturnsOkWithPreservations()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await GetAs("Dashboard User", ResourceURL);
        ICollection<ItemPreservationResponse>? contents = await response.Content.ReadFromJsonAsync<ICollection<ItemPreservationResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(contents);
        Assert.NotEmpty(contents);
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
    public async Task GetByID_Found_ReturnsOkWithPreservation(Guid id)
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));
        ItemPreservationResponse? contents = await response.Content.ReadFromJsonAsync<ItemPreservationResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(contents);
        Assert.Equal(id, contents.ID);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetByID_NotFound_ReturnsNotFoundWithError(Guid id)
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));
        string error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(error);
    }

    [Fact]
    public async Task GetItemsWithPreservation_InvalidAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();
        
        // When
        HttpResponseMessage response = await client.GetAsync(BaseURI(default(Guid), "items"));

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetItemsWithPreservation_PreservationWithItems_ReturnsOk(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id, "items"));
        ICollection<ItemResponse>? items = await response.Content.ReadFromJsonAsync<ICollection<ItemResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(items);
        Assert.NotEmpty(items);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000002")]
    public async Task GetItemsWithPreservation_PreservationWithNoItems_ReturnsNoContent(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id, "items"));

        // Then
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetItemsWithPreservation_PreservationNotFound_ReturnsNotFoundWithError(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id, "items"));
        string? error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(error);
    }
}