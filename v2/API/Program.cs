namespace API;

using API.Exceptions;
using API.Repositories;
using API.Services;

using Data;

using Microsoft.EntityFrameworkCore;

public class Program
{
    static async Task Main(string[] args)
    {
        WebApplication app = BuildApp(args);

        if (Convert.ToBoolean(Environment.GetEnvironmentVariable("SEED")))
        {
            await Seeder.Migrate(app);
            await Seeder.SeedDatabase(app);
        }

        app.MapControllers();

        app.UseExceptionHandler();

        app.Run();
    }

    static WebApplication BuildApp(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        SetupDbContext(builder);

        SetupServices(builder);

        return builder.Build();
    }

    static void SetupDbContext(WebApplicationBuilder builder)
    {
        string conString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string was not set.");

        builder.Services.AddDbContext<CargoHubDbContext>(options => options.UseNpgsql(conString));
    }

    static void SetupServices(WebApplicationBuilder builder) => builder.Services
    .AddScoped(typeof(IRepository<>), typeof(CargoHubRepository<>))
    .AddScoped<IOrderService, OrderService>()
    .AddScoped<IItemService, ItemService>()
    .AddScoped<ISupplierService, SupplierService>()
    .AddScoped<ILocationService, LocationService>()
    .AddScoped<IWarehouseService, WarehouseService>()
    .AddScoped<IItemPackagingService, ItemPackagingService>()
    .AddScoped<IItemPreservationService, ItemPreservationService>()
    .AddScoped<IClientService, ClientService>()
    .AddScoped<IItemAssortmentService, ItemAssortmentService>()
    .AddExceptionHandler<ExceptionHandler>()
    .AddProblemDetails()
    .AddControllers();
}
