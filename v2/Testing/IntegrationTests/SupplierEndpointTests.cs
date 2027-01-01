namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;

using API;
using API.DTOs;

public class SupplierEndpointTests : APIEndpointTests
{
    protected override string Resource => "suppliers";

    public SupplierEndpointTests(FakeAPIFactory<Program> factory) : base(factory) { }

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
    public async Task GetAllSuppliers_ReturnOK()
    {
        // when 
        HttpResponseMessage response = await GetAs("Dashboard User", ResourceURL);

        ICollection<SupplierResponse>? supplier = await response.Content.ReadFromJsonAsync<ICollection<SupplierResponse>>();

        // then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(supplier);
        Assert.NotEmpty(supplier);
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
    public async Task GetByID_Exists(Guid id)
    {
        // when
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));
        SupplierResponse? supplier = await response.Content.ReadFromJsonAsync<SupplierResponse>();

        // then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(supplier);
        Assert.Equal(id, supplier.ID);

    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]

    public async Task GetByID_NotExist(Guid id)
    {
        // when
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id));

        // then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetSupplierItems_InvalidAuth_ReturnsUnauthorized()
    {
        // Given
        HttpClient client = _factory.CreateClient();

        // When
        HttpResponseMessage response = await client.GetAsync(BaseURI(default(Guid), "items"));

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task GetSupplierItems_Exists(Guid id)
    {
        // when
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id, "items"));
        ICollection<ItemResponse>? items = await response.Content.ReadFromJsonAsync<ICollection<ItemResponse>>();

        //then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(items);
        Assert.NotEmpty(items);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetSupplierItems_SupplierNotFound(Guid id)
    {
        // when
        HttpResponseMessage response = await GetAs("Dashboard User", BaseURI(id, "items"));

        // then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

}