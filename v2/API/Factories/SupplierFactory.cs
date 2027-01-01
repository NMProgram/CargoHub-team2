namespace API.Factories;

using API.DTOs;
using API.Models;

public static class SupplierFactory
{
    public static SupplierResponse ToResponse(Supplier splr) => new SupplierResponse
    {
        ID = splr.ID,
        Address = AddressFactory.ToResponse(splr.Address),
        Contact = ContactFactory.ToResponse(splr.Contact),
        Name = splr.Name,
        Reference = splr.Reference,
        Items = splr.Items.Select(ItemFactory.ToResponse).ToArray()
    };

    public static Supplier ExampleSupplier1 => new Supplier
    {
        ID = Guid.NewGuid(),
        AddressID = Guid.NewGuid(),
        ContactID = Guid.NewGuid(),
        Name = "Mo",
        Reference = "Mo's Chocolade",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow,
        Address = new Address
        {
            ID = Guid.NewGuid(),
            StreetAddress = "Goeiemorgenstraat 133",
            City = "Almere",
            ZipCode = "4454GB",
            Province = "Noord-Holland",
            Country = "Nederland",
            CreatedAt = DateTimeOffset.UnixEpoch,
            UpdatedAt = DateTimeOffset.UtcNow

        },
        Contact = new Contact
        {
            ID = Guid.NewGuid(),
            Name = "Joep Veenstra",
            PhoneNumber = "0612133449",
            EmailAddress = "veenstrajoep@outlook.com",
            CreatedAt = DateTimeOffset.UnixEpoch,
            UpdatedAt = DateTimeOffset.UtcNow
        },
        Items = []
    };

    public static Supplier ExampleSupplier2 => new Supplier
    {
        ID = Guid.NewGuid(),
        AddressID = Guid.NewGuid(),
        ContactID = Guid.NewGuid(),
        Name = "Piet",
        Reference = "Piets Popcorn",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow,
        Address = new Address
        {
            ID = Guid.NewGuid(),
            StreetAddress = "Goeiemiddagstraat 177",
            City = "Groningen",
            ZipCode = "8888AP",
            Province = "Groningen",
            Country = "Nederland",
            CreatedAt = DateTimeOffset.UnixEpoch,
            UpdatedAt = DateTimeOffset.UtcNow

        },
        Contact = new Contact
        {
            ID = Guid.NewGuid(),
            Name = "Pieter Jansen",
            PhoneNumber = "0677777786",
            EmailAddress = "p.jansen@outlook.com",
            CreatedAt = DateTimeOffset.UnixEpoch,
            UpdatedAt = DateTimeOffset.UtcNow
        },
        Items = []
    };

    public static SupplierResponse WithItems(ItemResponse[] items) => new SupplierResponse
    {
        ID = Guid.NewGuid(),
        Name = "Mo",
        Reference = "Mo's Chocolade",
        Address = AddressFactory.ToResponse(AddressFactory.ExampleAddress1),
        Contact = ContactFactory.ToResponse(ContactFactory.ExampleContact1),
        Items = items
    };

}

