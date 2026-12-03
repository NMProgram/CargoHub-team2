namespace IntegrationTests;

using API.Data;
using API.Models;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.Sqlite;

using System.Runtime.CompilerServices;

public class MemoryAppFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    private readonly SqliteConnection _connection = new SqliteConnection("Data Source=:memory:");
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();
        builder.ConfigureServices(services =>
        {
            RemoveOldDbContext(services);

            services.AddDbContext<CargoHubDbContext>((container, options) =>
            {
                options.UseSqlite(_connection);
            });

            MemoryAppFactory<TProgram>.SetupDatabase(services);

        });

        builder.UseEnvironment("Development");
    }

    private static void RemoveOldDbContext(IServiceCollection services)
    {
        ServiceDescriptor? dbContextDescriptor = services.SingleOrDefault(d =>
            d.ServiceType == typeof(IDbContextOptionsConfiguration<CargoHubDbContext>));

        if (dbContextDescriptor is not null)
        {
            services.Remove(dbContextDescriptor);
        }
    }

    private static void SetupDatabase(IServiceCollection services)
    {
        using IServiceScope scope = services.BuildServiceProvider().CreateScope();

        CargoHubDbContext context = scope.ServiceProvider.GetRequiredService<CargoHubDbContext>();

        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        MemoryAppFactory<TProgram>.SeedDatabase(context);
    }

    private static void SeedDatabase(CargoHubDbContext ctx)
    {
        DateTimeOffset offset = new DateTimeOffset(2025, 8, 20, 23, 0, 0, TimeSpan.FromHours(1));
        ItemPackaging packaging = new ItemPackaging
        {
            ID = 1,
            Name = "Single",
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
        ItemAssortment assortment = new ItemAssortment
        {
            ID = 1,
            Name = "Aardappelen, groente en fruit",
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
            Name = "Jumbo",
            Address = address,
            Contact = contact,
            CreatedAt = offset,
            UpdatedAt = offset,
        };

        Warehouse warehouse = new Warehouse
        {
            ID = 1,
            Code = "123",
            Name = "Jumbo Warehouse 1",
            Address = address,
            Contact = contact,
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

        ctx.ItemPackagings.AddRange(packaging);
        ctx.ItemAssortments.AddRange(assortment);
        ctx.ItemPreservations.AddRange(preservation);
        ctx.Addresses.AddRange(address);
        ctx.Contacts.AddRange(contact);
        ctx.Suppliers.AddRange(supplier);
        ctx.Items.AddRange(item);
        ctx.Orders.AddRange(order);
        ctx.SaveChanges();
    }
}