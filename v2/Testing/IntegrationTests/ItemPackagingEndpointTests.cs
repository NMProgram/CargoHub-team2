namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class ItemPackagingEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string PackagingURL = "http://localhost:5041/api/packagings";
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

public class ItemPreservationEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string PreservationURL = "http://localhost:5041/api/preservations";
    private readonly FakeAPIFactory<Program> _factory;

    public ItemPreservationEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithPreservations()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync(PreservationURL);
        ICollection<ItemPreservationResponse>? contents = await response.Content.ReadFromJsonAsync<ICollection<ItemPreservationResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(contents);
        Assert.NotEmpty(contents);
    }

    [Theory]
    [InlineData(1)]
    public async Task GetByID_Found_ReturnsOkWithPreservation(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{PreservationURL}/{id}");
        ItemPreservationResponse? contents = await response.Content.ReadFromJsonAsync<ItemPreservationResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(contents);
        Assert.Equal(id, contents.ID);
    }

    [Theory]
    [InlineData(-1)]
    public async Task GetByID_NotFound_ReturnsNotFoundWithError(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{PreservationURL}/{id}");
        string error = await response.Content.ReadAsStringAsync();

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEmpty(error);
    }
}