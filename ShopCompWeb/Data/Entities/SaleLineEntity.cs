namespace ShopCompWeb.Data.Entities;

public class SaleLineEntity
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public SaleEntity? Sale { get; set; }
    public int ProductId { get; set; }
    public ProductEntity? Product { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal LineTotal { get; set; }
}
