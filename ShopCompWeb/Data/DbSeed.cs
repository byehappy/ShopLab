using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopCompWeb.Data.Entities;

namespace ShopCompWeb.Data;

public static class DbSeed
{
    public static async Task EnsureSeedAsync(ShopCompDbContext db, IPasswordHasher<UserEntity> passwordHasher, CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);

        if (await db.Users.AnyAsync(ct))
        {
            return;
        }

        var seller = new UserEntity
        {
            Login = "seller01",
            FullName = "Иванов И.И.",
            Role = "Продавец",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        seller.PasswordHash = passwordHasher.HashPassword(seller, "Seller123!");

        var manager = new UserEntity
        {
            Login = "manager01",
            FullName = "Петров П.П.",
            Role = "Менеджер",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        manager.PasswordHash = passwordHasher.HashPassword(manager, "Manager123!");

        db.Users.AddRange(seller, manager);
        await db.SaveChangesAsync(ct);

        var catLaptop = new CategoryEntity { Name = "Ноутбуки", Description = "Портативные ПК" };
        var catPeriph = new CategoryEntity { Name = "Периферия", Description = "Мыши, клавиатуры" };
        db.Categories.AddRange(catLaptop, catPeriph);
        await db.SaveChangesAsync(ct);

        var supplier = new SupplierEntity
        {
            Name = "TechSupply LLC",
            Phone = "+7-900-000-00-00",
            Email = "info@techsupply.example",
            Address = "Москва, ул. Складская, 1"
        };
        db.Suppliers.Add(supplier);
        await db.SaveChangesAsync(ct);

        db.Products.AddRange(
            new ProductEntity
            {
                Name = "Lenovo ThinkBook 16",
                Sku = "NB-LEN-TB16",
                CategoryId = catLaptop.Id,
                SupplierId = supplier.Id,
                SalePrice = 89000m,
                StockQuantity = 0,
                LowStockThreshold = 3,
                ParticipateInAutoWriteOff = false,
                CreatedAt = DateTime.UtcNow
            },
            new ProductEntity
            {
                Name = "Logitech M185",
                Sku = "MS-LOG-M185",
                CategoryId = catPeriph.Id,
                SupplierId = supplier.Id,
                SalePrice = 1400m,
                StockQuantity = 0,
                LowStockThreshold = 10,
                ParticipateInAutoWriteOff = false,
                CreatedAt = DateTime.UtcNow
            },
            new ProductEntity
            {
                Name = "Демо-товар для автосписания",
                Sku = "DEMO-AUTO",
                CategoryId = catPeriph.Id,
                SupplierId = supplier.Id,
                SalePrice = 100m,
                StockQuantity = 5,
                LowStockThreshold = 2,
                ParticipateInAutoWriteOff = true,
                CreatedAt = DateTime.UtcNow
            });
        await db.SaveChangesAsync(ct);
    }
}
