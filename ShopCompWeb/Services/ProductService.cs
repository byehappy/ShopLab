using Microsoft.EntityFrameworkCore;
using ShopCompWeb.Data;
using ShopCompWeb.Data.Entities;

namespace ShopCompWeb.Services;

public sealed class ProductService
{
    private readonly ShopCompDbContext _db;

    public ProductService(ShopCompDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ProductEntity>> GetProductsFilteredAsync(int? categoryId, string? search, CancellationToken ct = default)
    {
        var q = _db.Products.AsNoTracking().Include(p => p.Category).Include(p => p.Supplier).AsQueryable();
        if (categoryId is > 0)
        {
            q = q.Where(p => p.CategoryId == categoryId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(p => p.Name.Contains(s) || p.Sku.Contains(s));
        }

        return await q.OrderBy(p => p.Name).ToListAsync(ct);
    }

    public async Task<ProductEntity?> GetProductAsync(int id, CancellationToken ct = default)
    {
        return await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task AddProductAsync(
        string name, string sku, int categoryId, int supplierId, decimal salePrice, int lowStockThreshold, bool participateInAutoWriteOff,
        CancellationToken ct = default)
    {
        if (await _db.Products.AnyAsync(p => p.Sku == sku.Trim(), ct))
        {
            throw new InvalidOperationException($"SKU «{sku}» уже занят.");
        }

        _db.Products.Add(new ProductEntity
        {
            Name = name.Trim(),
            Sku = sku.Trim(),
            CategoryId = categoryId,
            SupplierId = supplierId,
            SalePrice = salePrice,
            StockQuantity = 0,
            LowStockThreshold = lowStockThreshold,
            ParticipateInAutoWriteOff = participateInAutoWriteOff,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateProductAsync(
        int id, string name, string sku, int categoryId, int supplierId, decimal salePrice, int lowStockThreshold, bool participateInAutoWriteOff,
        CancellationToken ct = default)
    {
        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new InvalidOperationException("Товар не найден.");
        var skuT = sku.Trim();
        if (await _db.Products.AnyAsync(x => x.Sku == skuT && x.Id != id, ct))
        {
            throw new InvalidOperationException($"SKU «{skuT}» уже занят.");
        }

        p.Name = name.Trim();
        p.Sku = skuT;
        p.CategoryId = categoryId;
        p.SupplierId = supplierId;
        p.SalePrice = salePrice;
        p.LowStockThreshold = lowStockThreshold;
        p.ParticipateInAutoWriteOff = participateInAutoWriteOff;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<string?> TryDeleteProductAsync(int id, CancellationToken ct = default)
    {
        if (await _db.SaleLines.AnyAsync(l => l.ProductId == id, ct))
        {
            return "Нельзя удалить товар: есть строки продаж.";
        }

        if (await _db.StockMovements.AnyAsync(m => m.ProductId == id, ct))
        {
            return "Нельзя удалить товар: есть движения по складу.";
        }

        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null)
        {
            return "Товар не найден.";
        }

        _db.Products.Remove(p);
        await _db.SaveChangesAsync(ct);
        return null;
    }
}
