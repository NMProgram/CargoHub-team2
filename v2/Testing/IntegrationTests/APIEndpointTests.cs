namespace IntegrationTests;

using API;

public abstract class APIEndpointTests : IClassFixture<FakeAPIFactory<Program>>
{
    protected FakeAPIFactory<Program> _factory;

    protected string BaseURL => $"http://localhost:5041/api/{Resource}";
    protected string BaseURI(params object[] resources) => BaseURL + '/' + string.Join('/', resources);

    protected APIEndpointTests(FakeAPIFactory<Program> factory)
    {
        _factory = factory;
    }

    protected abstract string Resource { get; }
}
