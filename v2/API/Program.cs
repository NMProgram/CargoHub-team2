namespace API;

using System.Text;

using API.Exceptions;
using API.Repositories;
using API.Services;
using API.Services.Security;

using Data;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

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

        app.UseAuthentication();

        app.UseAuthorization();

        app.Run();
    }

    static WebApplication BuildApp(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        SetupDbContext(builder);

        SetupServices(builder);

        SetupAuth(builder);

        return builder.Build();
    }

    static void SetupDbContext(WebApplicationBuilder builder)
    {
        string conString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string was not set.");

        builder.Services.AddDbContext<CargoHubDbContext>(options => options.UseNpgsql(conString));
    }

    static void SetupAuth(WebApplicationBuilder builder)
    {
        string key = builder.Configuration["JWT_KEY"]
            ?? throw new KeyNotFoundException("JWT_KEY environment variable was not set.");

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = false,
                    ValidateIssuer = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
                };
            });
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
    .AddScoped<IAuthService, AuthService>()
    .AddScoped<IHashService, BCryptHashService>()
    .AddScoped<ITokenService, JwtTokenService>()
    .AddExceptionHandler<ExceptionHandler>()
    .AddProblemDetails()
    .AddControllers();
}
