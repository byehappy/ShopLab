using Microsoft.EntityFrameworkCore;
using ShopCompWeb.Data;
using ShopCompWeb.Data.Entities;
using MovementType = ShopCompWeb.Data.MovementType;
using SaleStatus = ShopCompWeb.Data.SaleStatus;

namespace ShopCompWeb.Services;

public sealed class SaleWorkflowService
{
    private readonly ShopCompDbContext _db;

    public SaleWorkflowService(ShopCompDbContext db)
    {
        _db = db;
    }

    public async Task<SaleEntity> CreateCompletedSaleAsync(int sellerUserId, int productId, int quantity, decimal discountPercent, CancellationToken ct = default)
    {
        var seller = await _db.Users.FirstOrDefaultAsync(u => u.Id == sellerUserId, ct)
                     ?? throw new InvalidOperationException("Продавец не найден.");
        if (seller.Role != "Продавец" && seller.Role != "Менеджер")
        {
            throw new InvalidOperationException("Оформление продажи недоступно для этой роли.");
        }

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == productId, ct)
                      ?? throw new InvalidOperationException("Товар не найден.");

        ShopLab.Module.StockRules.EnsureCanSell(product.StockQuantity, quantity, product.Name);

        var lineTotal = ShopLab.Module.PricingCalculator.CalculateTotal(product.SalePrice, quantity, discountPercent);
        var total = decimal.Round(lineTotal, 2, MidpointRounding.AwayFromZero);

        product.StockQuantity -= quantity;

        var sale = new SaleEntity
        {
            SellerUserId = sellerUserId,
            SaleDateTime = DateTime.UtcNow,
            TotalAmount = total,
            Status = SaleStatus.Completed,
            Lines = new List<SaleLineEntity>
            {
                new()
                {
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.SalePrice,
                    DiscountPercent = discountPercent,
                    LineTotal = lineTotal
                }
            }
        };
        _db.Sales.Add(sale);
        await _db.SaveChangesAsync(ct);

        _db.StockMovements.Add(new StockMovementEntity
        {
            ProductId = productId,
            UserId = sellerUserId,
            Type = MovementType.Sale,
            Quantity = quantity,
            Comment = "Списание при продаже",
            OccurredAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return await _db.Sales.AsNoTracking()
            .Include(s => s.Lines).ThenInclude(l => l.Product!)
            .Include(s => s.Seller)
            .FirstAsync(s => s.Id == sale.Id, ct);
    }

    public async Task<SaleEntity?> GetSaleAsync(int saleId, CancellationToken ct = default)
    {
        return await _db.Sales.AsNoTracking()
            .Include(s => s.Lines).ThenInclude(l => l.Product!)
            .Include(s => s.Seller)
            .FirstOrDefaultAsync(s => s.Id == saleId, ct);
    }
}
