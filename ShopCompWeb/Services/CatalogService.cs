using Microsoft.EntityFrameworkCore;
using ShopCompWeb.Data;
using ShopCompWeb.Data.Entities;

namespace ShopCompWeb.Services;

public sealed class CatalogService
{
    private readonly ShopCompDbContext _db;

    public CatalogService(ShopCompDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CategoryEntity>> GetCategoriesAsync(CancellationToken ct = default)
    {
        return await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct);
    }

    public async Task<CategoryEntity?> GetCategoryAsync(int id, CancellationToken ct = default)
    {
        return await _db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task AddCategoryAsync(string name, string? description, CancellationToken ct = default)
    {
        _db.Categories.Add(new CategoryEntity { Name = name.Trim(), Description = description?.Trim() });
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateCategoryAsync(int id, string name, string? description, CancellationToken ct = default)
    {
        var c = await _db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new InvalidOperationException("Категория не найдена.");
        c.Name = name.Trim();
        c.Description = description?.Trim();
        await _db.SaveChangesAsync(ct);
    }

    public async Task<string?> TryDeleteCategoryAsync(int id, CancellationToken ct = default)
    {
        if (await _db.Products.AnyAsync(p => p.CategoryId == id, ct))
        {
            return "Нельзя удалить категорию: есть товары.";
        }

        var c = await _db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (c is null)
        {
            return "Категория не найдена.";
        }

        _db.Categories.Remove(c);
        await _db.SaveChangesAsync(ct);
        return null;
    }

    public async Task<IReadOnlyList<SupplierEntity>> GetSuppliersAsync(CancellationToken ct = default)
    {
        return await _db.Suppliers.AsNoTracking().OrderBy(s => s.Name).ToListAsync(ct);
    }

    public async Task<SupplierEntity?> GetSupplierAsync(int id, CancellationToken ct = default)
    {
        return await _db.Suppliers.FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public async Task AddSupplierAsync(string name, string phone, string? email, string? address, CancellationToken ct = default)
    {
        _db.Suppliers.Add(new SupplierEntity
        {
            Name = name.Trim(),
            Phone = phone.Trim(),
            Email = email?.Trim(),
            Address = address?.Trim()
        });
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateSupplierAsync(int id, string name, string phone, string? email, string? address, CancellationToken ct = default)
    {
        var s = await _db.Suppliers.FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new InvalidOperationException("Поставщик не найден.");
        s.Name = name.Trim();
        s.Phone = phone.Trim();
        s.Email = email?.Trim();
        s.Address = address?.Trim();
        await _db.SaveChangesAsync(ct);
    }

    public async Task<string?> TryDeleteSupplierAsync(int id, CancellationToken ct = default)
    {
        if (await _db.Products.AnyAsync(p => p.SupplierId == id, ct))
        {
            return "Нельзя удалить поставщика: есть товары.";
        }

        var s = await _db.Suppliers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (s is null)
        {
            return "Поставщик не найден.";
        }

        _db.Suppliers.Remove(s);
        await _db.SaveChangesAsync(ct);
        return null;
    }
}
