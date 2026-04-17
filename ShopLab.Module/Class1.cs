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

public sealed record SaleReportRecord(
    int SaleId,
    string Seller,
    string Category,
    string Product,
    int Quantity,
    decimal UnitPrice,
    decimal DiscountPercent)
{
    public decimal Total => PricingCalculator.CalculateTotal(UnitPrice, Quantity, DiscountPercent);
}

public static class MockSalesDataFactory
{
    public static List<SaleReportRecord> Generate(int count, int seed = 42)
    {
        var rnd = new Random(seed);
        var sellers = Enumerable.Range(1, 12).Select(i => $"seller{i:00}").ToArray();
        var categories = new[] { "Ноутбуки", "Мониторы", "Периферия", "Комплектующие", "Аксессуары" };
        var products = Enumerable.Range(1, 100).Select(i => $"Product-{i:000}").ToArray();

        var result = new List<SaleReportRecord>(count);
        for (var i = 1; i <= count; i++)
        {
            var seller = sellers[rnd.Next(sellers.Length)];
            var category = categories[rnd.Next(categories.Length)];
            var product = products[rnd.Next(products.Length)];
            var quantity = rnd.Next(1, 8);
            var price = rnd.Next(500, 120000);
            var discount = rnd.Next(0, 21);

            result.Add(new SaleReportRecord(i, seller, category, product, quantity, price, discount));
        }

        return result;
    }
}

public sealed class ReportBenchmarkResult
{
    public required string Algorithm { get; init; }
    public required long SequentialMs { get; init; }
    public required long ParallelMs { get; init; }
    public required decimal SpeedupX { get; init; }
}

public static class ReportAlgorithms
{
    public static Dictionary<string, decimal> TurnoverBySellerSequential(IEnumerable<SaleReportRecord> sales)
    {
        return sales
            .GroupBy(s => s.Seller)
            .ToDictionary(g => g.Key, g => g.Sum(s => HeavyTotalComputation(s.Total)));
    }

    public static Dictionary<string, decimal> TurnoverBySellerParallel(IEnumerable<SaleReportRecord> sales)
    {
        var grouped = sales.GroupBy(s => s.Seller).ToList();
        var result = new Dictionary<string, decimal>();
        var sync = new object();

        Parallel.ForEach(grouped, group =>
        {
            var sum = group.Sum(s => HeavyTotalComputation(s.Total));
            lock (sync)
            {
                result[group.Key] = sum;
            }
        });

        return result;
    }

    public static Dictionary<string, decimal> TurnoverByCategorySequential(IEnumerable<SaleReportRecord> sales)
    {
        return sales
            .GroupBy(s => s.Category)
            .ToDictionary(g => g.Key, g => g.Sum(s => HeavyTotalComputation(s.Total)));
    }

    public static Dictionary<string, decimal> TurnoverByCategoryParallel(IEnumerable<SaleReportRecord> sales)
    {
        var grouped = sales.GroupBy(s => s.Category).ToList();
        var result = new Dictionary<string, decimal>();
        var sync = new object();

        Parallel.ForEach(grouped, group =>
        {
            var sum = group.Sum(s => HeavyTotalComputation(s.Total));
            lock (sync)
            {
                result[group.Key] = sum;
            }
        });

        return result;
    }

    public static List<(string Product, int Quantity)> TopProductsByQuantitySequential(IEnumerable<SaleReportRecord> sales, int top = 10)
    {
        return sales
            .GroupBy(s => s.Product)
            .Select(g => (Product: g.Key, Quantity: g.Sum(s => HeavyQuantityComputation(s.Quantity))))
            .OrderByDescending(x => x.Quantity)
            .Take(top)
            .ToList();
    }

    public static List<(string Product, int Quantity)> TopProductsByQuantityParallel(IEnumerable<SaleReportRecord> sales, int top = 10)
    {
        var grouped = sales.GroupBy(s => s.Product).ToList();
        var result = new List<(string Product, int Quantity)>();
        var sync = new object();

        Parallel.ForEach(grouped, group =>
        {
            var quantity = group.Sum(s => HeavyQuantityComputation(s.Quantity));
            lock (sync)
            {
                result.Add((group.Key, quantity));
            }
        });

        return result
            .OrderByDescending(x => x.Quantity)
            .Take(top)
            .ToList();
    }

    private static decimal HeavyTotalComputation(decimal value)
    {
        var x = value;
        for (var i = 0; i < 20; i++)
        {
            x = decimal.Round((x * 1.0001m) - 0.0001m, 4, MidpointRounding.AwayFromZero);
        }

        return x;
    }

    private static int HeavyQuantityComputation(int value)
    {
        var x = value;
        for (var i = 0; i < 2000; i++)
        {
            x += (i % 3) - 1;
        }

        return x;
    }
}
