namespace API;

using API.Repositories;
using API.Services;

using Data;

using Microsoft.EntityFrameworkCore;

public class Program
{
    static void Main(string[] args)
    {
        WebApplication app = BuildApp(args);

        Seeder.SeedDatabase(app);

        app.MapControllers();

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
        string conString = builder.Configuration.GetConnectionString("Default") ??
            throw new InvalidOperationException("Connection string was not found.");

        builder.Services.AddDbContext<CargoHubDbContext>(options => options.UseNpgsql(conString));
    }

    static void SetupServices(WebApplicationBuilder builder) => builder.Services
    .AddScoped(typeof(IRepository<>), typeof(CargoHubRepository<>))
    .AddScoped<IOrderService, OrderService>()
    .AddScoped<IItemService, ItemService>()
    .AddControllers();
}
