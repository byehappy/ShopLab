using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using ShopCompWeb.Data;
using ShopCompWeb.Data.Entities;
using ShopCompWeb.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.Configure<AutoWriteOffOptions>(builder.Configuration.GetSection("AutoWriteOff"));

var conn = builder.Configuration.GetConnectionString("DefaultConnection")
           ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
var serverVersion = new MySqlServerVersion(new Version(8, 0, 34));
builder.Services.AddDbContext<ShopCompDbContext>(options =>
    options.UseMySql(conn, serverVersion));

builder.Services.AddSingleton<IPasswordHasher<UserEntity>, PasswordHasher<UserEntity>>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<StockOperationsService>();
builder.Services.AddScoped<SaleWorkflowService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<AutoWriteOffService>();
builder.Services.AddHostedService<AutoWriteOffBackgroundService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShopCompDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UserEntity>>();
    await DbSeed.EnsureSeedAsync(db, hasher);
}

await app.RunAsync();
