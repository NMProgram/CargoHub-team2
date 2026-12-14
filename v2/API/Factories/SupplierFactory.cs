namespace API.Factories;

using API.DTOs;
using API.Models;

public static class SupplierFactory
{
    public static SupplierResponse ToResponse(Supplier splr) => new SupplierResponse
    {
        ID = splr.ID,
        Address = AddressFactory.ToResponse(AddressFactory.ExampleAddress1),
        Contact = ContactFactory.ToResponse(ContactFactory.ExampleContact1),
        Name = splr.Name,
        Reference = splr.Reference,
        Items = splr.Items.Select(ItemFactory.ToResponse).ToArray()
    };

    public static Supplier ExampleSupplier1 => new Supplier
    {
        ID = 1,
        AddressID = 1,
        ContactID = 1,
        Name = "Mo",
        Reference = "Mo's Chocolade",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow,
        Address = new Address
        {
            ID = 1,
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
            ID = 1,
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
        ID = 2,
        AddressID = 2,
        ContactID = 2,
        Name = "Piet",
        Reference = "Piets Popcorn",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow,
        Address = new Address
        {
            ID = 2,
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
            ID = 2,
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
        ID = 1,
        Name = "Mo",
        Reference = "Mo's Chocolade",
        Address = new AddressResponse
        {
            ID = 1,
            StreetAddress = "Goeiemorgenstraat 133",
            City = "Almere",
            ZipCode = "4454GB",
            Province = "Noord-Holland",
            Country = "Nederland"

        },
        Contact = new ContactResponse
        {
            ID = 1,
            Name = "Joep Veenstra",
            PhoneNumber = "0612133449",
            EmailAddress = "veenstrajoep@outlook.com"
        },
        Items = items
    };

}