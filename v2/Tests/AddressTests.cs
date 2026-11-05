namespace Tests;

using API.Models;
using API.Repositories;

/*
Step 1: Write requirements \/
Step 2: Write failing test \/
Step 3: Make test pass \/
Step 4: Refactor 

One address \/
Equals (if PK matches) \/
object.Equals
object.GetHashCode
Null value \/
All addresses returned
Address with ID returned
No match -> null
*/

using API.Services;
using Moq;

public class AddressTests
{
    [Fact]
    public void GetAddresses_GivenAddresses_ReturnsSameAddresses()
    {
        // Given
        Address[] address = [
            new Address(),
            new Address() { City = "Some City" }
        ];

        var mock = new Mock<IRepository<Address>>();
        mock.Setup(r => r.GetAll()).Returns(address);

        AddressService service = new AddressService(mock.Object);

        // When
        ICollection<Address> found = service.GetAddresses();

        // Then
        Assert.Equal(address, found);
        mock.Verify(r => r.GetAll(), Times.Once());
    }
}

/*
Get a warehouse \/
Convert to warehouse \/
Add warehouse name \/
Equals \/
Null -> Null \/
Multiple Warehouses \/
Add other properties \/
Address object \/
Add to warehouse \/
Contact object \/
Add to warehouse \/
Repository \/


IWarehouseService

*/