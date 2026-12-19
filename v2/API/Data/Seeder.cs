namespace API.Data;

using System.Text.Json;

using Microsoft.EntityFrameworkCore;

public static class Seeder
{
    public static async Task SeedDatabase(WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var ctx = scope.ServiceProvider.GetRequiredService<CargoHubDbContext>();
        await ctx.Database.EnsureDeletedAsync();
        await ctx.Database.MigrateAsync();

        HandleSeeding(ctx.Addresses, "addresses");
        HandleSeeding(ctx.Contacts, "contacts");

        HandleSeeding(ctx.Clients, "clients");
        HandleSeeding(ctx.Warehouses, "warehouses");
        HandleSeeding(ctx.Suppliers, "suppliers");

        HandleSeeding(ctx.Locations, "locations");

        HandleSeeding(ctx.ItemAssortments, "itemassortments");
        HandleSeeding(ctx.ItemPackagings, "itempackagings");
        HandleSeeding(ctx.ItemPreservations, "itempreservations");
        HandleSeeding(ctx.Items, "items");

        HandleSeeding(ctx.Inventories, "inventories");

        HandleSeeding(ctx.Transfers, "transfers");
        HandleSeeding(ctx.TransferItems, "transferitems");
        HandleSeeding(ctx.Orders, "orders");
        HandleSeeding(ctx.OrderItems, "orderitems");


        HandleSeeding(ctx.PaymentTypes, "paymenttypes");
        HandleSeeding(ctx.ShipmentStatuses, "shipmentstatuses");
        HandleSeeding(ctx.ShippingMethods, "shippingmethods");
        HandleSeeding(ctx.Shipments, "shipments");
        HandleSeeding(ctx.ShipmentItems, "shipmentitems");

        HandleSeeding(ctx.Users, "users");
        HandleSeeding(ctx.Roles, "roles");
        HandleSeeding(ctx.UserRoles, "userroles");
        ctx.SaveChanges();
    }

    public static async Task Migrate(WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var ctx = scope.ServiceProvider.GetRequiredService<CargoHubDbContext>();
        await ctx.Database.EnsureDeletedAsync();
        await ctx.Database.MigrateAsync();
    }

    private static void HandleSeeding<T>(DbSet<T> set, string fileName)
    where T : class
    {
        T[] values = JsonSerializer.Deserialize<T[]>(File.ReadAllText($"Data/SeedData/{fileName}.json"))!;
        set.AddRange(values);
    }
}
