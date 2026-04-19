using ShopLab.Module;

namespace ShopLab.Tests;

public class DomainAlgorithmsTests
{
    [Fact]
    public void PricingCalculator_CalculateTotal_AppliesDiscount()
    {
        var total = PricingCalculator.CalculateTotal(100m, 2, 10m);
        Assert.Equal(180m, total);
    }

    [Fact]
    public void PricingCalculator_CalculateDiscount_IsRounded()
    {
        var d = PricingCalculator.CalculateDiscount(99.99m, 5m);
        Assert.Equal(5.00m, d);
    }

    [Fact]
    public void StockRules_HasEnoughStock_RespectsQuantities()
    {
        Assert.True(StockRules.HasEnoughStock(10, 5));
        Assert.False(StockRules.HasEnoughStock(3, 5));
    }

    [Fact]
    public void StockRules_EnsurePositiveQuantity_ThrowsWhenZero()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            StockRules.EnsurePositiveQuantity(0, "q"));
    }

    [Fact]
    public void ReportCalculator_CalculateTurnover_SumsTotals()
    {
        var t = ReportCalculator.CalculateTurnover(new[] { 1.11m, 2.22m, 3.33m });
        Assert.Equal(6.66m, t);
    }

    [Fact]
    public void ReportCalculator_CalculateTurnoverBySeller_Groups()
    {
        var data = new List<(string Seller, decimal Total)>
        {
            ("a", 10m),
            ("a", 5m),
            ("b", 3m)
        };
        var d = ReportCalculator.CalculateTurnoverBySeller(data);
        Assert.Equal(15m, d["a"]);
        Assert.Equal(3m, d["b"]);
    }
}
