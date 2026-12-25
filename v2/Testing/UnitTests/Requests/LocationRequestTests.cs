namespace UnitTests.Requests;

using System.ComponentModel.DataAnnotations;

using API.DTOs;

public class LocationRequestTests
{
    private static LocationRequest ValidRequest => new LocationRequest
    {
        WarehouseID = Guid.NewGuid(),
        Code = "XXX-XXX-X00-X0-X0",
        Name = "Name"
    };

    [Fact]
    public void Validate_ValidCode_ReturnsNoErrors()
    {
        // Given
        LocationRequest req = ValidRequest with { Code = "XXX-XXX-X00-X0-X0" };

        // When
        IList<ValidationResult> results = TestUtils.Validate(req);

        // Then
        Assert.Empty(results);
    }

    [Theory]
    [InlineData("aaa")]
    [InlineData("Aaa")]
    [InlineData("AaA")]
    [InlineData("AA2")]
    [InlineData("AA!")]
    [InlineData("AAA|")]
    [InlineData("AAA")]
    [InlineData("AAA1")]
    [InlineData("AAA-aaa")]
    [InlineData("AAA-aaA")]
    [InlineData("AAA-AA1")]
    [InlineData("AAA-AAA|")]
    [InlineData("AAA-AAA")]
    [InlineData("AAA-AAA1")]
    [InlineData("AAA-AAA-a52")]
    [InlineData("AAA-AAA-A!2")]
    [InlineData("AAA-AAA-AVA")]
    [InlineData("AAA-AAA-A3A")]
    [InlineData("AAA-AAA-A33|")]
    [InlineData("AAA-AAA-A33")]
    [InlineData("AAA-AAA-A331")]
    [InlineData("AAA-AAA-A33-a1")]
    [InlineData("AAA-AAA-A33-AA")]
    [InlineData("AAA-AAA-A33-A")]
    [InlineData("AAA-AAA-A33-A1|")]
    [InlineData("AAA-AAA-A33-A1")]
    [InlineData("AAA-AAA-A33-A1A")]
    [InlineData("AAA-AAA-A33-A1-a1")]
    [InlineData("AAA-AAA-A33-A1-AX")]
    [InlineData("AAA-AAA-A33-A1-A")]
    [InlineData("AAA-AAA-A33-A1-A1-")]
    [InlineData("AAA-AAA-A33-A1-A11")]
    [InlineData("AAA-AAA-A33-A1-A1A")]
    public void Validate_InvalidCodeFormat_ReturnsError(string code)
    {
        // Given
        LocationRequest req = ValidRequest with { Code = code };

        // When
        IList<ValidationResult> results = TestUtils.Validate(req);

        // Then
        Assert.Single(results);
    }
}