namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class ItemEndpointTests : APIEndpointTests
{
    protected override string Resource => "items";

    public ItemEndpointTests(FakeAPIFactory<Program> factory) : base(factory) { }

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
    public async Task GetAll_ReturnsOKWithItems()
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", ResourceURL);
        ICollection<ItemResponse>? items = await response.Content.ReadFromJsonAsync<ICollection<ItemResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(items);
        Assert.NotEmpty(items);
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
    public async Task GetByID_Found_ReturnsOKWithItem(Guid id)
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));
        ItemResponse? item = await response.Content.ReadFromJsonAsync<ItemResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(item);
        Assert.Equal(id, item.ID);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetByID_NotFound_ReturnsNotFound(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
