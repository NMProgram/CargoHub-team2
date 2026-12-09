namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class ItemPackagingEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string PackagingURL = "http://localhost:5041/api/itemPackagings";
    private readonly FakeAPIFactory<Program> _factory;

    public ItemPackagingEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsOKWithPackagings()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage message = await client.GetAsync(PackagingURL);
        ICollection<ItemPackagingResponse>? result = await message.Content.ReadFromJsonAsync<ICollection<ItemPackagingResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, message.StatusCode);
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Theory]
    [InlineData(1)]
    public async Task GetByID_Found_ReturnsOKWithPackaging(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage message = await client.GetAsync($"{PackagingURL}/{id}");
        ItemPackagingResponse? result = await message.Content.ReadFromJsonAsync<ItemPackagingResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, message.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(id, result.ID);
    }

    [Theory]
    [InlineData(-1)]
    public async Task GetByID_NotFound_ReturnsOKWithPackaging(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage message = await client.GetAsync($"{PackagingURL}/{id}");

        // Then
        Assert.Equal(HttpStatusCode.NotFound, message.StatusCode);
    }
}