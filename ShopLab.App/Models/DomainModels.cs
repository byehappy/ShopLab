namespace ShopLab.App.Models;

public sealed record User(int Id, string Login, string Role);

public sealed record Category(int Id, string Name, DateTime CreatedDate);

public sealed record Supplier(int Id, string Name, string Phone, DateTime CreatedDate);

public sealed class Product
{
    public Product(int id, string name, int categoryId, int supplierId, decimal unitPrice, int stockQuantity, DateTime createdDate)
    {
        Id = id;
        Name = name;
        CategoryId = categoryId;
        SupplierId = supplierId;
        UnitPrice = unitPrice;
        StockQuantity = stockQuantity;
        CreatedDate = createdDate;
    }

    public int Id { get; }
    public string Name { get; }
    public int CategoryId { get; }
    public int SupplierId { get; }
    public decimal UnitPrice { get; }
    public int StockQuantity { get; set; }
    public DateTime CreatedDate { get; }
}

public sealed record Sale(int Id, int SellerId, DateTime CreatedAt, List<SaleLine> Lines, decimal TotalAmount);

public sealed record SaleLine(
    int Id,
    int ProductId,
    int Quantity,
    decimal UnitPrice,
    decimal DiscountPercent,
    decimal LineTotal);

public sealed record SaleDraftLine(int ProductId, int Quantity, decimal DiscountPercent);

public enum MovementType
{
    Income,
    Sale,
    ManualWriteOff,
    AutomaticWriteOff
}

public sealed record StockMovement(
    int Id,
    int ProductId,
    int? UserId,
    MovementType Type,
    int Quantity,
    string Reason)
{
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}
