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
        Name = "Mo",
        Reference = "Mo's Chocolade",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow,
        Address = AddressFactory.ExampleAddress1,
        Contact = ContactFactory.ExampleContact1,
        Items = []
    };

    public static Supplier ExampleSupplier2 => new Supplier
    {
        ID = 2,
        Name = "Piet",
        Reference = "Piets Popcorn",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow,
        Address = AddressFactory.ExampleAddress1,
        Contact = ContactFactory.ExampleContact1
    };

    public static SupplierResponse WithItems(ItemResponse[] items) => new SupplierResponse
    {
        ID = 1,
        Name = "Mo",
        Reference = "Mo's Chocolade",
        Address = AddressFactory.ToResponse(AddressFactory.ExampleAddress1),
        Contact = ContactFactory.ToResponse(ContactFactory.ExampleContact1),
        Items = items
    };

}