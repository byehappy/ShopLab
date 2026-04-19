using ShopCompWeb.Data;

namespace ShopCompWeb.Data.Entities;

public class SaleEntity
{
    public int Id { get; set; }
    public int SellerUserId { get; set; }
    public UserEntity? Seller { get; set; }
    public DateTime SaleDateTime { get; set; }
    public decimal TotalAmount { get; set; }
    public SaleStatus Status { get; set; } = SaleStatus.Completed;

    public ICollection<SaleLineEntity> Lines { get; set; } = new List<SaleLineEntity>();
}
