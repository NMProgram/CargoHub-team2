namespace UnitTests.Requests;

using System.ComponentModel.DataAnnotations;

using API.DTOs;

public class LocationRequestTests
{
    private static LocationRequest ValidRequest => new LocationRequest
    {
        WarehouseID = Guid.NewGuid(),
        Code = "XXX-XXX-X00-X0-X0",
        Name = "Zone X Aisle 00 Rack 0 Bin 0"
    };

    [Theory]
    [InlineData("XXX-XXX-X00-X0-X0")]
    [InlineData("XXX-XXX-X0-X000-X00000")]
    public void Validate_ValidCode_ReturnsNoErrors(string code)
    {
        // Given
        LocationRequest req = ValidRequest with { Code = code };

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
    [InlineData("AAA-AAA-A3")]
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

    [Theory]
    [InlineData("Zone X Aisle 9 Rack 6 Bin 7")]
    [InlineData("Zone Y Aisle 943 Rack 623 Bin 74")]
    public void Validate_ValidName_ReturnsNoError(string name)
    {
        // Given
        LocationRequest req = ValidRequest with { Name = name };

        // When
        IList<ValidationResult> results = TestUtils.Validate(req);

        // Then
        Assert.Empty(results);
    }

    [Theory]
    [InlineData("Zon E")]
    [InlineData("DSJD E")]
    [InlineData("Zone !")]
    [InlineData("ZoneA")]
    [InlineData("Zone E Aisle X")]
    [InlineData("Zone E Aisle !")]
    [InlineData("Zone E Aisl 2")]
    [InlineData("Zone E Aisle0")]
    [InlineData("Zone E Aisle 2 ")]
    [InlineData("Zone E Aisle 2 Rack X")]
    [InlineData("Zone E Aisle 2 Rack2")]
    [InlineData("Zone E Aisle 2 Rac 2")]
    [InlineData("Zone E Aisle 2 Rack 2 Bin X")]
    [InlineData("Zone E Aisle 2 Rack 2 Bin2")]
    [InlineData("Zone E Aisle 2 Rack 2 Bi 2")]
    [InlineData("Zone E Aisle 2 Rack 2 Bin")]
    [InlineData("Zone E Aisle 2 Rack 2 Bin 2 X")]
    public void Validate_InvalidNameFormat_ReturnsError(string name)
    {
        // Given
        LocationRequest req = ValidRequest with { Name = name };

        // When
        IList<ValidationResult> results = TestUtils.Validate(req);

        // Then
        Assert.Single(results);
    }
}
