namespace IntegrationTests;

using API;
using API.DTOs;
using System.Net;
using System.Net.Http.Json;

public class SupplierEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    private const string SuppliersURL = "http://localhost:5041/api/suppliers";

    private readonly FakeAPIFactory<Program> _factory;

    public SupplierEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAllSuppliers_ReturnOK()
    {
        // given
        HttpClient client = _factory.CreateClient();

        // when 
        HttpResponseMessage response = await client.GetAsync($"{SuppliersURL}");

        ICollection<SupplierResponse>? supplier = await response.Content.ReadFromJsonAsync<ICollection<SupplierResponse>>();
        

        // then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotEmpty(supplier);
        Assert.NotNull(supplier);
    }

    [Theory]
    [InlineData(1)]
    public async Task GetByID_Exists(int id)
    {
        // given
        HttpClient client = _factory.CreateClient();

        // when
        HttpResponseMessage response = await client.GetAsync($"{SuppliersURL}/{id}");
        SupplierResponse? supplier = await response.Content.ReadFromJsonAsync<SupplierResponse>();
        

        // then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(id, supplier.ID);
        Assert.NotNull(supplier);
        
    }

    [Theory]
    [InlineData(999)]

    public async Task GetByID_NotExist(int id)
    {
        // given
        HttpClient client = _factory.CreateClient();

        // when
        HttpResponseMessage response = await client.GetAsync($"{SuppliersURL}/{id}");

        // then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

}