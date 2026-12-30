namespace IntegrationTests;

using API.Data;
using API.Models;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Testcontainers.PostgreSql;

public class FakeAPIFactory<TProgram> : WebApplicationFactory<TProgram>, IAsyncLifetime where TProgram : class
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:alpine")
        .WithDatabase("cargohub")
        .WithUsername("admin")
        .WithPassword("PasswordTest123")
        .Build();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        Environment.SetEnvironmentVariable("JWT_KEY", "KEY_MUST_REALLY_BE_32_CHARS_LONG");
        Environment.SetEnvironmentVariable("JWT_EXPIRE_MINS", "2");
        await ResetDatabase();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:DefaultConnection", _postgres.GetConnectionString());
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    public async Task ResetDatabase()
    {
        using IServiceScope scope = Services.CreateScope();
        CargoHubDbContext context = scope.ServiceProvider.GetRequiredService<CargoHubDbContext>();
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();
        SeedDatabase(context);
    }

    private static void SeedDatabase(CargoHubDbContext ctx)
    {
        DateTimeOffset offset = new DateTime(2025, 8, 20, 0, 0, 0, kind: DateTimeKind.Utc);

        Role dashboardRole = new Role
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Dashboard User"
        };

        Role shipRole = new Role
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            Name = "Shipping Station User"
        };

        Role receiveRole = new Role
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000003"),
            Name = "Receiving Station User"
        };

        Role sgrRole = new Role
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000004"),
            Name = "Smartglass Reader"
        };

        Role opRole = new Role
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000005"),
            Name = "Order Picker"
        };

        Role fmRole = new Role
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000006"),
            Name = "Facility Mananger"
        };

        User fm = new User
        {
            Name = "Facility Manager",
            APIKey = BCrypt.Net.BCrypt.EnhancedHashPassword("Facility Manager"),
            Roles = [fmRole]
        };

        User op = new User
        {
            Name = "Order Picker",
            APIKey = BCrypt.Net.BCrypt.EnhancedHashPassword("Order Picker"),
            Roles = [opRole]
        };

        User sgr = new User
        {
            Name = "Smartglass Reader",
            APIKey = BCrypt.Net.BCrypt.EnhancedHashPassword("Smartglass Reader"),
            Roles = [sgrRole]
        };

        User receiveUser = new User
        {
            Name = "Receiving Station User",
            APIKey = BCrypt.Net.BCrypt.EnhancedHashPassword("Receiving Station User"),
            Roles = [receiveRole]
        };

        User shipUser = new User
        {
            Name = "Shipping Station User",
            APIKey = BCrypt.Net.BCrypt.EnhancedHashPassword("Shipping Station User"),
            Roles = [shipRole]
        };

        User dashboard = new User
        {
            Name = "Dashboard User",
            APIKey = BCrypt.Net.BCrypt.EnhancedHashPassword("Dashboard User"),
            Roles = [dashboardRole]
        };

        Warehouse warehouse = new Warehouse
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Code = "ABC-DEF",
            Name = "Jumbo Rotterdam",
            CreatedAt = DateTimeOffset.UnixEpoch,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        Warehouse warehouseNoLocations = new Warehouse
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Code = "ABC-DEF",
            Name = "Jumbo Rotterdam",
            CreatedAt = DateTimeOffset.UnixEpoch,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        Location location = new Location
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            WarehouseID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Code = "VGH-AMB-B12-R6-B7",
            Name = "Zone B, Aisle 2, Rack 4",
            CreatedAt = DateTimeOffset.UnixEpoch,
            UpdatedAt = DateTimeOffset.UtcNow,
        };

        ItemPackaging packaging = new ItemPackaging
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Single",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        ItemPackaging packagingWithNoItems = new ItemPackaging
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            Name = "Multipack",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        ItemPreservation preservation = new ItemPreservation
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Diepvries",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        ItemPreservation preservationWithNoItems = new ItemPreservation
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            Name = "Houdbaar",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        ItemAssortment assortment = new ItemAssortment
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Aardappelen, groente en fruit",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        ItemAssortment assortmentWithNoItems = new ItemAssortment
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            Name = "Bier en wijn",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        Address address = new Address
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            StreetAddress = "Leusderweg 152",
            City = "Amersfoort",
            ZipCode = "9704WL",
            Province = "Drenthe",
            Country = "Netherlands",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        Address address2 = new Address
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            StreetAddress = "Wiekslag 261",
            City = "Amersfoort",
            ZipCode = "8911EW",
            Province = "Flevoland",
            Country = "Netherlands",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        Address address3 = new Address
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000003"),
            StreetAddress = "Wiekslag 261",
            City = "Amersfoort",
            ZipCode = "8911EW",
            Province = "Flevoland",
            Country = "Netherlands",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        Contact contact = new Contact
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Thomas Spruyt",
            PhoneNumber = "(0252) 880957",
            EmailAddress = "heerkenssofia@koninklijke.com",
            CreatedAt = offset,
            UpdatedAt = offset
        };
        Supplier supplier = new Supplier
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Address = address,
            Contact = contact,
            Name = "FrieslandCampina Nederland B.V.",
            Reference = "Campina",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        Item item = new Item
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Packaging = packaging,
            Preservation = preservation,
            Assortment = assortment,
            Supplier = supplier,
            Description = "Jumbo Summer Sprinkles IJsjes 6 Stuks",
            Barcode = "4313291212776",
            ModelNumber = "VS-10414",
            CommodityCode = 6268604,
            UnitWeight = 0.336,
            CaseSize = 6,
            SupplierSKU = "SKU-9642297",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        Client client = new Client
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            AddressID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            ContactID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Jumbo Jobstraat",
            CreatedAt = offset,
            UpdatedAt = offset,
        };

        Order order = new Order
        {
            ID = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            IsShipped = false,
            OrderDate = offset,
            RequestDate = offset,
            CustomerPONumber = "01",
            ShippingNotes = "Example notes for the shipment",
            Client = client,
            ShipToClient = client,
            BillToClient = client,
            Warehouse = warehouse,
            CreatedAt = offset,
            UpdatedAt = offset,
        };

        ctx.Users.AddRange(fm, op, sgr, receiveUser, shipUser, dashboard);
        ctx.Clients.AddRange(client);
        ctx.Warehouses.AddRange(warehouse, warehouseNoLocations);
        ctx.Locations.AddRange(location);
        ctx.ItemPackagings.AddRange(packaging, packagingWithNoItems);
        ctx.ItemAssortments.AddRange(assortment, assortmentWithNoItems);
        ctx.ItemPreservations.AddRange(preservation, preservationWithNoItems);
        ctx.Addresses.AddRange(address, address2, address3);
        ctx.Contacts.AddRange(contact);
        ctx.Suppliers.AddRange(supplier);
        ctx.Items.AddRange(item);
        ctx.Orders.AddRange(order);
        ctx.SaveChanges();
    }
}