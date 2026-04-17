using ShopLab.Module;

namespace ShopLab.Tests;

[TestFixture]
public class ModuleCalculatorsTests
{
    [Test]
    public void PricingCalculator_CalculateTotal_WithDiscount_ReturnsExpectedValue()
    {
        var result = PricingCalculator.CalculateTotal(2500m, 4, 5m);

        Assert.That(result, Is.EqualTo(9500m));
    }

    [Test]
    public void PricingCalculator_CalculateDiscount_WithInvalidPercent_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PricingCalculator.CalculateDiscount(1000m, 150m));
    }

    [Test]
    public void StockRules_HasEnoughStock_WithSufficientQuantity_ReturnsTrue()
    {
        var result = StockRules.HasEnoughStock(10, 3);

        Assert.That(result, Is.True);
    }

    [Test]
    public void StockRules_EnsureCanSell_WithInsufficientStock_ThrowsException()
    {
        Assert.Throws<InvalidOperationException>(() => StockRules.EnsureCanSell(2, 5, "Test Product"));
    }

    [Test]
    public void ReportCalculator_CalculateTurnoverBySeller_ReturnsGroupedTotals()
    {
        var sales = new List<(string Seller, decimal Total)>
        {
            ("seller01", 1200m),
            ("seller01", 300m),
            ("seller02", 500m)
        };

        var result = ReportCalculator.CalculateTurnoverBySeller(sales);

        Assert.That(result["seller01"], Is.EqualTo(1500m));
        Assert.That(result["seller02"], Is.EqualTo(500m));
    }
}
