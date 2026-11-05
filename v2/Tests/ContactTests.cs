namespace Tests;

using API.Models;
using API.Repositories;
using API.Services;
using Moq;

public class ContactTests
{
    [Fact]
    public void GetContacts_GivenContacts_ReturnsSameContacts()
    {
        // Given
        Contact[] contacts = [
            new Contact(),
            new Contact() { Email = "some@email.com" }
        ];

        var mock = new Mock<IRepository<Contact>>();
        mock.Setup(r => r.GetAll()).Returns(contacts);

        ContactService service = new ContactService(mock.Object);

        // When
        ICollection<Contact> found = service.GetAddresses();

        // Then
        Assert.Equal(contacts, found);
        mock.Verify(r => r.GetAll(), Times.Once());
    }
}