using DeptAssets.Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

var provider = builder.Configuration["DatabaseProvider"]
    ?? Environment.GetEnvironmentVariable("DOTNET_DatabaseProvider")
    ?? "Sqlite";

switch (provider)
{
    case "SqlServer":
        builder.Services.AddDbContext<AppDbContext>(o =>
            o.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));
        break;
    case "Postgres":
        builder.Services.AddDbContext<AppDbContext>(o =>
            o.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));
        break;
    case "Sqlite":
        builder.Services.AddDbContext<AppDbContext>(o =>
            o.UseSqlite(builder.Configuration.GetConnectionString("Sqlite")));
        break;
    case "InMemory":
        builder.Services.AddDbContext<AppDbContext>(o =>
            o.UseInMemoryDatabase("DeptAssetsInMemory"));
        break;
    default:
        throw new InvalidOperationException($"Unknown DatabaseProvider: {provider}");
}

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!provider.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
        db.Database.Migrate();
}

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Equipment}/{action=Index}/{id?}");
app.Run();
