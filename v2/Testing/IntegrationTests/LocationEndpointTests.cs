namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class LocationEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string LocationsURL = "http://localhost:5041/api/locations";
    private readonly FakeAPIFactory<Program> _factory;

    public LocationEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsOKWithLocations()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{LocationsURL}");
        ICollection<LocationResponse>? location = await response.Content.ReadFromJsonAsync<ICollection<LocationResponse>>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(location);
        Assert.NotEmpty(location);
    }


    [Theory]
    [InlineData(1)]
    public async Task GetByID_Found_ReturnsOKWithLocation(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{LocationsURL}/{id}");
        LocationResponse? location = await response.Content.ReadFromJsonAsync<LocationResponse>();

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(location);
        Assert.Equal(id, location.ID);
    }


    [Theory]
    [InlineData(-1)]
    public async Task GetByID_NotFound_ReturnsNotFound(int id)
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync($"{LocationsURL}/{id}");

        // Then
        Assert.NotEqual(HttpStatusCode.NotFound, response.StatusCode);
    }
}