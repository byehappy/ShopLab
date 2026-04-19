using Microsoft.EntityFrameworkCore;
using ShopCompWeb.Data;
using ShopCompWeb.Data.Entities;

namespace ShopCompWeb.Services;

public sealed class ReportService
{
    private readonly ShopCompDbContext _db;

    public ReportService(ShopCompDbContext db)
    {
        _db = db;
    }

    public async Task<Dictionary<string, decimal>> GetTurnoverBySellerAsync(DateTime fromUtc, DateTime toUtcExclusive, CancellationToken ct = default)
    {
        var rows = await _db.Sales.AsNoTracking()
            .Where(s => s.SaleDateTime >= fromUtc && s.SaleDateTime < toUtcExclusive)
            .Join(_db.Users.AsNoTracking(), s => s.SellerUserId, u => u.Id, (s, u) => new { u.Login, s.TotalAmount })
            .ToListAsync(ct);

        var tuples = rows.Select(r => (Seller: r.Login, Total: r.TotalAmount));
        return ShopLab.Module.ReportCalculator.CalculateTurnoverBySeller(tuples);
    }

    public async Task<IReadOnlyList<ProductEntity>> GetLowStockAsync(int threshold, CancellationToken ct = default)
    {
        return await _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.StockQuantity <= threshold)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);
    }
}
