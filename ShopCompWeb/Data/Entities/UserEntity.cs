namespace ShopCompWeb.Data.Entities;

public class UserEntity
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<SaleEntity> Sales { get; set; } = new List<SaleEntity>();
    public ICollection<StockMovementEntity> StockMovements { get; set; } = new List<StockMovementEntity>();
}
