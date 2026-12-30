namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class ItemAssortmentEndpointTests : APIEndpointTests
{
    protected override string Resource => "assortments";

    public ItemAssortmentEndpointTests(FakeAPIFactory<Program> factory) : base(factory) { }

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
    public async Task GetAll_ReturnsAssortments()
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", ResourceURL);
        ICollection<ItemAssortmentResponse>? results = await response.Content.ReadFromJsonAsync<ICollection<ItemAssortmentResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(results);
        Assert.NotEmpty(results);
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
    public async Task GetByID_Found_ReturnsOkWithAssortment(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));
        ItemAssortmentResponse? result = await response.Content.ReadFromJsonAsync<ItemAssortmentResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(id, result.ID);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetByID_NotFound_ReturnsNotFoundWithError(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));
        string error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(error);
    }

    [Fact]
    public async Task GetItemsWithAssortment_InvalidAuth_ReturnsUnauthorized()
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
    public async Task GetItemsWithAssortment_FoundAssortment_ReturnsOkWithItems(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id, "items"));
        ICollection<ItemResponse>? result = await response.Content.ReadFromJsonAsync<ICollection<ItemResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetItemsWithAssortment_AssortmentNotFound_ReturnsNotFoundWithError(Guid id)
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id, "items"));
        string? error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(error);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000002")]
    public async Task GetItemsWithAssortment_NoItems_ReturnsNoContent(Guid id)
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id, "items"));

        // Then
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}