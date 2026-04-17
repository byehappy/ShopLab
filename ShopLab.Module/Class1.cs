namespace ShopLab.Module;

public static class PricingCalculator
{
    public static decimal CalculateDiscount(decimal amount, decimal discountPercent)
    {
        ValidatePercent(discountPercent, nameof(discountPercent));
        return decimal.Round(amount * (discountPercent / 100m), 2, MidpointRounding.AwayFromZero);
    }

    public static decimal CalculateTotal(decimal unitPrice, int quantity, decimal discountPercent = 0m)
    {
        StockRules.EnsurePositiveQuantity(quantity, nameof(quantity));
        ValidatePercent(discountPercent, nameof(discountPercent));

        var gross = unitPrice * quantity;
        var discount = CalculateDiscount(gross, discountPercent);
        return decimal.Round(gross - discount, 2, MidpointRounding.AwayFromZero);
    }

    private static void ValidatePercent(decimal percent, string argName)
    {
        if (percent < 0m || percent > 100m)
        {
            throw new ArgumentOutOfRangeException(argName, "Percent must be in range 0..100.");
        }
    }
}

public static class StockRules
{
    public static bool HasEnoughStock(int stockQuantity, int requestedQuantity)
    {
        EnsureNonNegative(stockQuantity, nameof(stockQuantity));
        EnsurePositiveQuantity(requestedQuantity, nameof(requestedQuantity));
        return stockQuantity >= requestedQuantity;
    }

    public static void EnsureCanSell(int stockQuantity, int requestedQuantity, string productName)
    {
        if (!HasEnoughStock(stockQuantity, requestedQuantity))
        {
            throw new InvalidOperationException(
                $"Insufficient stock for '{productName}'. Available={stockQuantity}, requested={requestedQuantity}.");
        }
    }

    public static void EnsurePositiveQuantity(int quantity, string argName)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(argName, "Quantity must be greater than zero.");
        }
    }

    public static void EnsureNonNegative(int value, string argName)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(argName, "Value cannot be negative.");
        }
    }
}

public static class ReportCalculator
{
    public static decimal CalculateTurnover(IEnumerable<decimal> saleTotals)
    {
        return decimal.Round(saleTotals.Sum(), 2, MidpointRounding.AwayFromZero);
    }

    public static Dictionary<string, decimal> CalculateTurnoverBySeller(IEnumerable<(string Seller, decimal Total)> sales)
    {
        return sales
            .GroupBy(x => x.Seller)
            .ToDictionary(g => g.Key, g => decimal.Round(g.Sum(x => x.Total), 2, MidpointRounding.AwayFromZero));
    }
}
