using ShopCompWeb.Data;

namespace ShopCompWeb.Data.Entities;

public class StockMovementEntity
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public ProductEntity? Product { get; set; }
    public int? UserId { get; set; }
    public UserEntity? User { get; set; }
    public int? SupplierId { get; set; }
    public SupplierEntity? Supplier { get; set; }
    public MovementType Type { get; set; }
    public int Quantity { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; }
}
