using Microsoft.EntityFrameworkCore;
using ShopCompWeb.Data;
using ShopCompWeb.Data.Entities;
using MovementType = ShopCompWeb.Data.MovementType;

namespace ShopCompWeb.Services;

public sealed class StockOperationsService
{
    private readonly ShopCompDbContext _db;

    public StockOperationsService(ShopCompDbContext db)
    {
        _db = db;
    }

    public async Task RegisterIncomeAsync(int productId, int quantity, int userId, int? supplierId, CancellationToken ct = default)
    {
        ShopLab.Module.StockRules.EnsurePositiveQuantity(quantity, nameof(quantity));
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == productId, ct)
                      ?? throw new InvalidOperationException("Товар не найден.");
        _ = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new InvalidOperationException("Пользователь не найден.");

        product.StockQuantity += quantity;
        _db.StockMovements.Add(new StockMovementEntity
        {
            ProductId = productId,
            UserId = userId,
            SupplierId = supplierId,
            Type = MovementType.Income,
            Quantity = quantity,
            Comment = "Приход от поставщика",
            OccurredAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }

    public async Task<IReadOnlyList<ProductEntity>> GetBalancesAsync(CancellationToken ct = default)
    {
        return await _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<StockMovementEntity>> GetMovementsAsync(DateTime fromUtc, DateTime toUtcExclusive, CancellationToken ct = default)
    {
        return await _db.StockMovements.AsNoTracking()
            .Include(m => m.Product)
            .Include(m => m.User)
            .Include(m => m.Supplier)
            .Where(m => m.OccurredAt >= fromUtc && m.OccurredAt < toUtcExclusive)
            .OrderBy(m => m.OccurredAt)
            .ToListAsync(ct);
    }

    public async Task WriteOffManualAsync(int productId, int quantity, string reason, int managerId, CancellationToken ct = default)
    {
        var manager = await _db.Users.FirstOrDefaultAsync(u => u.Id == managerId, ct)
                      ?? throw new InvalidOperationException("Пользователь не найден.");
        if (manager.Role != "Менеджер")
        {
            throw new InvalidOperationException("Ручное списание доступно только менеджеру.");
        }

        ShopLab.Module.StockRules.EnsurePositiveQuantity(quantity, nameof(quantity));
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == productId, ct)
                      ?? throw new InvalidOperationException("Товар не найден.");
        ShopLab.Module.StockRules.EnsureCanSell(product.StockQuantity, quantity, product.Name);
        product.StockQuantity -= quantity;
        _db.StockMovements.Add(new StockMovementEntity
        {
            ProductId = productId,
            UserId = managerId,
            Type = MovementType.ManualWriteOff,
            Quantity = quantity,
            Comment = reason.Trim(),
            OccurredAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }
}
