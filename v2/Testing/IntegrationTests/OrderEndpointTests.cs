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
    [InlineData(1)]
    public async Task GetByID_Found_ReturnsOKWithOrder(int id)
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
    [InlineData(-1)]
    public async Task GetByID_NotFound_ReturnsNotFound(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{OrdersURL}/{id}");

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(1)]
    public async Task GetOrderItems_ReturnsOK(int id)
    {
        // given
        HttpClient client = _factory.CreateClient();
        
        // when
        HttpResponseMessage result = await client.GetAsync($"{OrdersURL}/{id}/items");
        Console.WriteLine($"RESULT CONTENTTTTT: {result.Content}");
        Console.WriteLine($"RESULT STATUSCODEEE: {result.StatusCode}");
        ICollection<ItemResponse>? items = await result.Content.ReadFromJsonAsync<ICollection<ItemResponse>>();

        // then
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.NotNull(items);
        Assert.NotEmpty(items);

    }
}