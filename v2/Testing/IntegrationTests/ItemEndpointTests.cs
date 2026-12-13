namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class ItemEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string ItemsURL = "http://localhost:5041/api/items";
    private readonly FakeAPIFactory<Program> _factory;

    public ItemEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsOKWithItems()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{ItemsURL}");
        ICollection<ItemResponse>? items = await response.Content.ReadFromJsonAsync<ICollection<ItemResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(items);
        Assert.NotEmpty(items);
    }

    [Theory]
    [InlineData(1)]
    public async Task GetByID_Found_ReturnsOKWithItem(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{ItemsURL}/{id}");
        ItemResponse? item = await response.Content.ReadFromJsonAsync<ItemResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(item);
        Assert.Equal(id, item.ID);
    }

    [Theory]
    [InlineData(-1)]
    public async Task GetByID_NotFound_ReturnsNotFound(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{ItemsURL}/{id}");

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(1)]
    public async Task GetByAssortment_WithItems_ReturnsOkWithItems(int assortmentID)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{ItemsURL}?assortmentID={assortmentID}");
        ICollection<ItemResponse>? items = await response.Content.ReadFromJsonAsync<ICollection<ItemResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(items);
        Assert.NotEmpty(items);
    }

    [Theory]
    [InlineData(-1)]
    public async Task GetByAssortment_NoItems_ReturnsNoContent(int assortmentID)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{ItemsURL}?assortmentID={assortmentID}");

        // Then
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}
