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
        await SetupDatabase(Services);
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

    private static async Task SetupDatabase(IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        CargoHubDbContext context = scope.ServiceProvider.GetRequiredService<CargoHubDbContext>();
        await context.Database.MigrateAsync();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
        SeedDatabase(context);
    }

    private static void SeedDatabase(CargoHubDbContext ctx)
    {
        DateTimeOffset offset = new DateTime(2025, 8, 20, 0, 0, 0, kind: DateTimeKind.Utc);
        Warehouse warehouse = new Warehouse
        {
            ID = 1,
            AddressID = 1,
            ContactID = 1,
            Code = "ABC-DEF",
            Name = "Jumbo Rotterdam",
            CreatedAt = DateTimeOffset.UnixEpoch,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        Warehouse warehouseNoLocations = new Warehouse
        {
            ID = 2,
            AddressID = 2,
            ContactID = 1,
            Code = "ABC-DEF",
            Name = "Jumbo Rotterdam",
            CreatedAt = DateTimeOffset.UnixEpoch,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        Location location = new Location
        {
            ID = 1,
            WarehouseID = 1,
            Code = "VGH-AMB-B12-R6-B7",
            Name = "Zone B, Aisle 2, Rack 4",
            CreatedAt = DateTimeOffset.UnixEpoch,
            UpdatedAt = DateTimeOffset.UtcNow,
        };

        ItemPackaging packaging = new ItemPackaging
        {
            ID = 1,
            Name = "Single",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        ItemPackaging packagingWithNoItems = new ItemPackaging
        {
            ID = 2,
            Name = "Multipack",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        ItemPreservation preservation = new ItemPreservation
        {
            ID = 1,
            Name = "Diepvries",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        ItemPreservation preservationWithNoItems = new ItemPreservation
        {
            ID = 2,
            Name = "Houdbaar",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        ItemAssortment assortment = new ItemAssortment
        {
            ID = 1,
            Name = "Aardappelen, groente en fruit",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        ItemAssortment assortmentWithNoItems = new ItemAssortment
        {
            ID = 2,
            Name = "Bier en wijn",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        Address address = new Address
        {
            ID = 1,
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
            ID = 2,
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
            ID = 1,
            Name = "Thomas Spruyt",
            PhoneNumber = "(0252) 880957",
            EmailAddress = "heerkenssofia@koninklijke.com",
            CreatedAt = offset,
            UpdatedAt = offset
        };
        Supplier supplier = new Supplier
        {
            ID = 1,
            Address = address,
            Contact = contact,
            Name = "FrieslandCampina Nederland B.V.",
            Reference = "Campina",
            CreatedAt = offset,
            UpdatedAt = offset
        };

        Item item = new Item
        {
            ID = 1,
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
            ID = 1,
            AddressID = 1,
            ContactID = 1,
            Name = "Jumbo Jobstraat",
            CreatedAt = offset,
            UpdatedAt = offset,
        };

        Order order = new Order
        {
            ID = 1,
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

        ShipmentStatus status = new ShipmentStatus
        {
            ID = 1,
            Name = "Pending"
        };
        ShippingMethod method = new ShippingMethod
        {
            ID = 1,
            Name = "Ground"
        };
        PaymentType paymentType = new PaymentType
        {
            ID = 1,
            Name = "Manual"
        };

        Shipment shipment = new Shipment
        {
            ID = 1,
            TimeShipped = offset,
            IsIncoming = false,
            CarrierName = "PostNL",
            Order = order,
            Status = status,
            Method = method,
            PaymentType = paymentType,
            Items = [item],
            CreatedAt = offset,
            UpdatedAt = offset,
        };

        ctx.Clients.AddRange(client);
        ctx.Warehouses.AddRange(warehouse, warehouseNoLocations);
        ctx.Locations.AddRange(location);
        ctx.ItemPackagings.AddRange(packaging, packagingWithNoItems);
        ctx.ItemAssortments.AddRange(assortment, assortmentWithNoItems);
        ctx.ItemPreservations.AddRange(preservation, preservationWithNoItems);
        ctx.Addresses.AddRange(address, address2);
        ctx.Contacts.AddRange(contact);
        ctx.Suppliers.AddRange(supplier);
        ctx.Items.AddRange(item);
        ctx.Orders.AddRange(order);
        ctx.Shipments.AddRange(shipment);
        ctx.SaveChanges();
    }
}