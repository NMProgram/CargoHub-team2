namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class ItemAssortmentEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string AssortmentURL = "http://localhost:5041/api/assortments";
    private readonly FakeAPIFactory<Program> _factory;

    public ItemAssortmentEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsAssortments()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync(AssortmentURL);
        ICollection<ItemAssortmentResponse>? results = await response.Content.ReadFromJsonAsync<ICollection<ItemAssortmentResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(results);
        Assert.NotEmpty(results);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetByID_Found_ReturnsOkWithAssortment(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{AssortmentURL}/{id}");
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
        HttpResponseMessage response = await client.GetAsync($"{AssortmentURL}/{id}");
        string error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(error);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetItemsWithAssortment_FoundAssortment_ReturnsOkWithItems(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{AssortmentURL}/{id}/items");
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
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{AssortmentURL}/{id}/items");
        string? error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(error);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000002")]
    public async Task GetItemsWithAssortment_NoItems_ReturnsNoContent(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{AssortmentURL}/{id}/items");

        // Then
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}