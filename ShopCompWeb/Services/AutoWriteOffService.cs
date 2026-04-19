using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ShopCompWeb.Data;
using ShopCompWeb.Data.Entities;
using MovementType = ShopCompWeb.Data.MovementType;

namespace ShopCompWeb.Services;

public sealed class AutoWriteOffService
{
    private readonly ShopCompDbContext _db;
    private readonly ILogger<AutoWriteOffService> _logger;

    public AutoWriteOffService(ShopCompDbContext db, ILogger<AutoWriteOffService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<int> ApplyDemoRulesAsync(CancellationToken ct = default)
    {
        var products = await _db.Products
            .Where(p => p.ParticipateInAutoWriteOff && p.StockQuantity > 0)
            .ToListAsync(ct);

        if (products.Count == 0)
        {
            return 0;
        }

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        var count = 0;
        foreach (var product in products)
        {
            var qty = 1;
            if (product.StockQuantity < qty)
            {
                continue;
            }

            product.StockQuantity -= qty;
            _db.StockMovements.Add(new StockMovementEntity
            {
                ProductId = product.Id,
                UserId = null,
                SupplierId = null,
                Type = MovementType.AutomaticWriteOff,
                Quantity = qty,
                Comment = "Автоматическое списание",
                OccurredAt = DateTime.UtcNow
            });
            count++;
        }

        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        _logger.LogInformation("Auto write-off applied to {Count} product(s).", count);
        return count;
    }
}
