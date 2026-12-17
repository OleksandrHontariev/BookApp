using DataLayer.EfCode;
using Microsoft.EntityFrameworkCore;
using ServiceLayer.DatabaseServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not exists.");

builder.Services.AddDbContext<EfCoreContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<EfCoreContext>();
    var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

    var arePendingMigrations = (await context.Database.GetPendingMigrationsAsync()).Any();
    await context.Database.MigrateAsync();
    if (arePendingMigrations)
    {
        await context.SeedDatabaseIfNoBooksAsync(env.WebRootPath);
    }
}

app.UseRouting();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
.WithStaticAssets();

app.Run();
