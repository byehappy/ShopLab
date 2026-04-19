namespace ShopCompWeb.Data.Entities;

public class SupplierEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }

    public ICollection<ProductEntity> Products { get; set; } = new List<ProductEntity>();
    public ICollection<StockMovementEntity> StockMovements { get; set; } = new List<StockMovementEntity>();
}
