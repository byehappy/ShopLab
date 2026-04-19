namespace ShopCompWeb.Data.Entities;

public class ProductEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public CategoryEntity? Category { get; set; }
    public int SupplierId { get; set; }
    public SupplierEntity? Supplier { get; set; }
    public decimal SalePrice { get; set; }
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; }
    public bool ParticipateInAutoWriteOff { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<SaleLineEntity> SaleLines { get; set; } = new List<SaleLineEntity>();
    public ICollection<StockMovementEntity> StockMovements { get; set; } = new List<StockMovementEntity>();
}
