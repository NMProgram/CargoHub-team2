namespace UnitTests.Requests;

using System.ComponentModel.DataAnnotations;

using API.DTOs;

public class ClientRequestTests
{
    private static ClientRequest BaseRequest => new ClientRequest
    {
        AddressID = Guid.NewGuid(),
        ContactID = Guid.NewGuid(),
        Name = "Some Place Yes 123"
    };

    [Theory]
    [InlineData("Jumbo Emmer-Compascuum Ilsesingel")]
    [InlineData("Jumbo Krimpen aan den IJssel Yasmindreef")]
    [InlineData("Jumbo Heeten Nisabaan")]
    [InlineData("Jumbo Marum Chlo\u00e9hof")]
    public void Validate_ValidName_ReturnsNoError(string name)
    {
        // Given
        ClientRequest req = BaseRequest with { Name = name };

        // When
        IList<ValidationResult> results = TestUtils.Validate(req);

        // Then
        Assert.Empty(results);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Jumbo")]
    [InlineData("Jumbo ")]
    [InlineData("Jumbo There")]
    [InlineData("Jumbo There ")]
    [InlineData("Jumbo 1 Something")]
    public void Validate_InvalidName_ReturnsError(string? name)
    {
        // Given
        ClientRequest req = BaseRequest with { Name = name! };

        // When
        IList<ValidationResult> results = TestUtils.Validate(req);

        // Then
        Assert.Single(results);
    }
}