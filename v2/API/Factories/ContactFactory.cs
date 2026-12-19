namespace API.Factories;

using API.DTOs;
using API.Models;

public static class ContactFactory
{
    public static ContactResponse ToResponse(Contact contact) => new ContactResponse
    {
        ID = contact.ID,
        Name = contact.Name,
        PhoneNumber = contact.PhoneNumber,
        EmailAddress = contact.EmailAddress,
    };

    public static Contact ExampleContact1 => new Contact
    {
        ID = Guid.NewGuid(),
        Name = "John Doe",
        PhoneNumber = "06 951725532",
        EmailAddress = "johndoe@gmail.com",
        CreatedAt = DateTimeOffset.UnixEpoch,
        UpdatedAt = DateTimeOffset.UtcNow
    };
}