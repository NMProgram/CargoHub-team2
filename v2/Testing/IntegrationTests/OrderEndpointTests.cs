namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;


public class OrderEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string OrdersURL = "http://localhost:5041/api/orders";
    private readonly FakeAPIFactory<Program> _factory;

    public OrderEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsOKWithOrders()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{OrdersURL}");
        ICollection<OrderResponse>? order = await response.Content.ReadFromJsonAsync<ICollection<OrderResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(order);
        Assert.NotEmpty(order);
    }


    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetByID_Found_ReturnsOKWithOrder(Guid id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{OrdersURL}/{id}");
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
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{OrdersURL}/{id}");

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetItems_ReturnsOK(Guid id)
    {
        // given
        HttpClient client = _factory.CreateClient();

        // when
        HttpResponseMessage result = await client.GetAsync($"{OrdersURL}/{id}/items");
        ICollection<ItemResponse>? items = await result.Content.ReadFromJsonAsync<ICollection<ItemResponse>>();

        // then
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.NotNull(items);
        Assert.NotEmpty(items);

    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetItems_NotFound(Guid id)
    {
        // given
        HttpClient client = _factory.CreateClient();

        // when
        HttpResponseMessage result = await client.GetAsync($"{OrdersURL}/{id}/items");

        // then
        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);

    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetOrderItems_ReturnsOK(Guid id)
    {
        // given
        HttpClient client = _factory.CreateClient();

        // when
        HttpResponseMessage result = await client.GetAsync($"{OrdersURL}/{id}/orderitems");
        ICollection<OrderItemResponse>? orderitems = await result.Content.ReadFromJsonAsync<ICollection<OrderItemResponse>>();

        // then
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.NotNull(orderitems);
        Assert.NotEmpty(orderitems);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetOrderItems_NotFound(Guid id)
    {
        // given
        HttpClient client = _factory.CreateClient();

        // when
        HttpResponseMessage result = await client.GetAsync($"{OrdersURL}/{id}/orderitems");

        // then
        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);

    }
}