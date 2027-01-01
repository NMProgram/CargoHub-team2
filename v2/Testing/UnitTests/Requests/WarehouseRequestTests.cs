namespace UnitTests.Requests;

using System.ComponentModel.DataAnnotations;

using API.DTOs;

using static TestUtils;

public class WarehouseRequestTests
{
    private static WarehouseRequest ValidRequest => new WarehouseRequest
    {
        Name = "Jumbo LLC",
        Code = "AHC-YFS",
        AddressID = Guid.NewGuid(),
        ContactID = Guid.NewGuid(),
    };

    [Fact]
    public void Validate_ValidRequest_ReturnsNoErrors()
    {
        // Given
        WarehouseRequest req = ValidRequest;

        // When
        IList<ValidationResult> results = Validate(req);

        // Then
        Assert.Empty(results);
    }

    [Theory]
    [InlineData("-ABC")]
    [InlineData("AA-ABC")]
    [InlineData("AAAA-ABC")]
    [InlineData("ABC-")]
    [InlineData("ABC-AA")]
    [InlineData("ABC-AAAA")]
    [InlineData("ABC,DEF")]
    [InlineData("ABCDEF")]
    [InlineData("ABC.DEF")]
    [InlineData("123-ABC")]
    [InlineData("ABC-123")]
    [InlineData("abc-def")]
    [InlineData("-")]
    [InlineData(null)]
    public void Validate_InvalidCode_ReturnsError(string? code)
    {
        // Given
        WarehouseRequest req = ValidRequest with { Code = code! };

        // When
        IList<ValidationResult> results = Validate(req);

        // Then
        Assert.Single(results);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("AB")]
    public void Validate_InvalidName_ReturnsError(string? name)
    {
        // Given
        WarehouseRequest req = ValidRequest with { Name = name! };

        // When
        IList<ValidationResult> results = Validate(req);

        // Then
        Assert.Single(results);
    }
}
