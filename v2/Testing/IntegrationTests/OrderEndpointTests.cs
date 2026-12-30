namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class OrderEndpointTests : APIEndpointTests
{
    protected override string Resource => "orders";

    public OrderEndpointTests(FakeAPIFactory<Program> factory) : base(factory) { }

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
    public async Task GetAll_ReturnsOKWithOrders()
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", ResourceURL);
        ICollection<OrderResponse>? order = await response.Content.ReadFromJsonAsync<ICollection<OrderResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(order);
        Assert.NotEmpty(order);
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
    public async Task GetByID_Found_ReturnsOKWithOrder(Guid id)
    {
        // When
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));
        OrderResponse? order = await response.Content.ReadFromJsonAsync<OrderResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(order);
        Assert.Equal(id, order.ID);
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
}