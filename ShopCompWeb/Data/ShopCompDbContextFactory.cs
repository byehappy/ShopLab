using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ShopCompWeb.Data;

public class ShopCompDbContextFactory : IDesignTimeDbContextFactory<ShopCompDbContext>
{
    public ShopCompDbContext CreateDbContext(string[] args)
    {
        var conn = Environment.GetEnvironmentVariable("SHOPCOMP_MYSQL")
                   ?? "Server=localhost;Port=3306;Database=shopcomp;User=root;Password=;";
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 34));
        var options = new DbContextOptionsBuilder<ShopCompDbContext>()
            .UseMySql(conn, serverVersion)
            .Options;
        return new ShopCompDbContext(options);
    }
}
