namespace API.Factories;

using API.DTOs;
using API.Models;

public static class AddressFactory
{
    public static AddressResponse ToResponse(Address address) => new AddressResponse
    {
        ID = address.ID,
        StreetAddress = address.StreetAddress,
        City = address.City,
        ZipCode = address.ZipCode,
        Province = address.Province,
        Country = address.Country,
    };

    public static Address ExampleAddress1 => new Address
    {
        ID = Guid.NewGuid(),
        StreetAddress = "Wijnhaven 10",
        City = "Rotterdam",
        ZipCode = "1100AB",
        Province = "Zuid-Holland",
        Country = "Netherlands",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };
}