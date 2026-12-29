namespace IntegrationTests;

using API;

public abstract class APIEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    protected FakeAPIFactory<Program> _factory;

    protected const string BaseURL = "http://localhost:5041/api";
    protected string ResourceURL => $"{BaseURL}/{Resource}";
    protected string BaseURI(params object[] resources) => ResourceURL + '/' + string.Join('/', resources);

    protected APIEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    protected abstract string Resource { get; }
}
