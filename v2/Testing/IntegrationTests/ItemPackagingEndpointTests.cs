namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class ItemPackagingEndpointTests : APIEndpointTests
{
    public ItemPackagingEndpointTests(FakeAPIFactory<Program> factory) : base(factory) { }

    protected override string Resource => "packagings";

    [Fact]
    public async Task GetAll_ReturnsOKWithPackagings()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage message = await client.GetAsync(ResourceURL);
        ICollection<ItemPackagingResponse>? result = await message.Content.ReadFromJsonAsync<ICollection<ItemPackagingResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, message.StatusCode);
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetByID_Found_ReturnsOKWithPackaging(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage message = await client.GetAsync(BaseURI(id));
        ItemPackagingResponse? result = await message.Content.ReadFromJsonAsync<ItemPackagingResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, message.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(id, result.ID);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetByID_NotFound_ReturnsOKWithPackaging(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage message = await client.GetAsync(BaseURI(id));

        // Then
        Assert.Equal(HttpStatusCode.NotFound, message.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetItemsWithPackaging_FoundPackagingWithItems_ReturnsOKWithItems(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage message = await client.GetAsync(BaseURI(id, "items"));
        ICollection<ItemResponse>? items = await message.Content.ReadFromJsonAsync<ICollection<ItemResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, message.StatusCode);
        Assert.NotNull(items);
        Assert.NotEmpty(items);
        Assert.All(items, i => Assert.Equal(i.Packaging.ID, id));
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetItemsWithPackaging_PackagingNotFound_ReturnsNotFoundWithError(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage message = await client.GetAsync(BaseURI(id, "items"));
        string? error = await message.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, message.StatusCode);
        Assert.NotEmpty(error);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000002")]
    public async Task GetItemsWithPackaging_PackagingWithNoItems_ReturnsNoContent(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage message = await client.GetAsync(BaseURI(id, "items"));

        // Then
        Assert.Equal(HttpStatusCode.NoContent, message.StatusCode);
    }
}
