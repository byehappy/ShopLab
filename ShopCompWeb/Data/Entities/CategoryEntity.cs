namespace ShopCompWeb.Data.Entities;

public class CategoryEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<ProductEntity> Products { get; set; } = new List<ProductEntity>();
}
