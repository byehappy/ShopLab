using log4net;
using ShopLab.App.Models;
using ShopLab.Module;
using System.Diagnostics;

namespace ShopLab.App.Services;

public sealed class ShopService
{
    private readonly ILog _logger;

    private readonly List<Category> _categories = new();
    private readonly List<Supplier> _suppliers = new();
    private readonly List<Product> _products = new();
    private readonly List<Sale> _sales = new();
    private readonly List<StockMovement> _stockMovements = new();
    private readonly List<User> _users = new();

    public ShopService(ILog logger)
    {
        _logger = logger;
    }

    public void InitializeSampleData()
    {
        if (_users.Count > 0)
        {
            return;
        }

        SeedUsers();
        var laptopCategory = AddCategory("Ноутбуки");
        var peripheralsCategory = AddCategory("Периферия");
        var supplier = AddSupplier("TechSupply LLC", "+7-900-000-00-00");
        AddProduct("Lenovo ThinkBook 16", laptopCategory.Id, supplier.Id, 89000m);
        AddProduct("Logitech M185", peripheralsCategory.Id, supplier.Id, 1400m);
    }

    public void RunInteractiveConsole()
    {
        Console.WriteLine("=== ShopLab interactive mode ===");
        Console.WriteLine("Доступные тестовые пользователи:");
        Console.WriteLine("  seller01 / Продавец");
        Console.WriteLine("  manager01 / Менеджер");

        User? currentUser = null;

        while (true)
        {
            if (currentUser is null)
            {
                Console.Write("Логин: ");
                var login = Console.ReadLine()?.Trim() ?? string.Empty;
                Console.Write("Роль (Продавец/Менеджер): ");
                var role = Console.ReadLine()?.Trim() ?? string.Empty;
                try
                {
                    currentUser = Authorize(login, role);
                    Console.WriteLine($"Успешный вход: {currentUser.Login} ({currentUser.Role})");
                }
                catch (Exception ex)
                {
                    LogMethodError(nameof(RunInteractiveConsole), ex, $"Login failed for login={login}, role={role}");
                    Console.WriteLine($"Ошибка входа: {ex.Message}");
                }

                continue;
            }

            PrintMenu(currentUser);
            Console.Write("Выберите пункт: ");
            var choice = Console.ReadLine()?.Trim() ?? string.Empty;

            try
            {
                switch (choice)
                {
                    case "1":
                        ListCategories();
                        break;
                    case "2":
                        AddCategory(ReadRequiredString("Название категории: "));
                        break;
                    case "3":
                        ListSuppliers();
                        break;
                    case "4":
                        var supName = ReadRequiredString("Название поставщика: ");
                        var phone = ReadRequiredString("Телефон: ");
                        AddSupplier(supName, phone);
                        break;
                    case "5":
                        ListProducts();
                        break;
                    case "6":
                        CreateProductInteractive();
                        break;
                    case "7":
                        RegisterIncomeInteractive(currentUser.Id);
                        break;
                    case "8":
                        CreateSaleInteractive(currentUser.Id);
                        break;
                    case "9":
                        ShowCurrentStock();
                        break;
                    case "10":
                        if (currentUser.Role != "Менеджер")
                        {
                            Console.WriteLine("Операция доступна только менеджеру.");
                            break;
                        }
                        WriteOffManualInteractive(currentUser.Id);
                        break;
                    case "11":
                        if (currentUser.Role != "Менеджер")
                        {
                            Console.WriteLine("Операция доступна только менеджеру.");
                            break;
                        }
                        ShowSalesTurnoverBySeller(DateTime.UtcNow.AddYears(-1), DateTime.UtcNow.AddYears(1));
                        break;
                    case "12":
                        if (currentUser.Role != "Менеджер")
                        {
                            Console.WriteLine("Операция доступна только менеджеру.");
                            break;
                        }
                        var threshold = ReadInt("Порог низкого остатка: ");
                        ShowLowStockProducts(threshold);
                        break;
                    case "13":
                        RunDemoScenario();
                        break;
                    case "14":
                        currentUser = null;
                        LogMethodCall(nameof(RunInteractiveConsole), "User logged out");
                        Console.WriteLine("Выход из пользователя.");
                        break;
                    case "15":
                        RunParallelBenchmark();
                        break;
                    case "0":
                        Console.WriteLine("Завершение работы.");
                        return;
                    default:
                        LogMethodWarn(nameof(RunInteractiveConsole), $"Unknown menu choice='{choice}'");
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }
            }
            catch (Exception ex)
            {
                LogMethodError(nameof(RunInteractiveConsole), ex, $"Failed to process menu choice='{choice}'");
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    public void RunDemoScenario()
    {
        var seller = Authorize("seller01", "Продавец");
        var manager = Authorize("manager01", "Менеджер");
        var laptop = _products.First(p => p.Name.Contains("Lenovo", StringComparison.OrdinalIgnoreCase));
        var mouse = _products.First(p => p.Name.Contains("Logitech", StringComparison.OrdinalIgnoreCase));

        RegisterIncome(laptop.Id, 10, manager.Id);
        RegisterIncome(mouse.Id, 25, manager.Id);

        var sale = CreateSale(seller.Id, new List<SaleDraftLine>
        {
            new(laptop.Id, 1, 5m),
            new(mouse.Id, 2, 0m)
        });

        PrintSaleDocument(sale.Id);
        WriteOffManual(mouse.Id, 1, "Повреждение упаковки", manager.Id);
        WriteOffAutomatic(laptop.Id, 1, "Автосписание: демонстрационный образец");

        ShowCurrentStock();
        ShowStockMovementReport(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1));
        ShowSalesTurnoverBySeller(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1));
        ShowLowStockProducts(10);
    }

    private void SeedUsers()
    {
        _users.Add(new User(1, "seller01", "Продавец"));
        _users.Add(new User(2, "manager01", "Менеджер"));
        LogMethodCall(nameof(SeedUsers), "Users seeded");
    }

    public User Authorize(string login, string role)
    {
        var user = _users.FirstOrDefault(u => u.Login == login && u.Role == role)
                   ?? throw new InvalidOperationException($"User not found: {login}/{role}");
        LogMethodCall(nameof(Authorize), $"Authorized user={user.Login}, role={user.Role}");
        return user;
    }

    public Category AddCategory(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название категории не может быть пустым.", nameof(name));
        }

        var category = new Category(_categories.Count + 1, name, DateTime.UtcNow);
        _categories.Add(category);
        LogMethodCall(nameof(AddCategory), $"Added category '{name}'");
        return category;
    }

    public Supplier AddSupplier(string name, string phone)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название поставщика не может быть пустым.", nameof(name));
        }

        var supplier = new Supplier(_suppliers.Count + 1, name, phone, DateTime.UtcNow);
        _suppliers.Add(supplier);
        LogMethodCall(nameof(AddSupplier), $"Added supplier '{name}'");
        return supplier;
    }

    public Product AddProduct(string name, int categoryId, int supplierId, decimal unitPrice)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название товара не может быть пустым.", nameof(name));
        }
        if (!_categories.Any(c => c.Id == categoryId))
        {
            throw new ArgumentException($"Категория с Id={categoryId} не найдена.", nameof(categoryId));
        }
        if (!_suppliers.Any(s => s.Id == supplierId))
        {
            throw new ArgumentException($"Поставщик с Id={supplierId} не найден.", nameof(supplierId));
        }
        if (unitPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Цена должна быть больше нуля.");
        }

        var product = new Product(_products.Count + 1, name, categoryId, supplierId, unitPrice, 0, DateTime.UtcNow);
        _products.Add(product);
        LogMethodCall(nameof(AddProduct), $"Added product '{name}', price={unitPrice}");
        return product;
    }

    public void RegisterIncome(int productId, int quantity, int userId)
    {
        StockRules.EnsurePositiveQuantity(quantity, nameof(quantity));
        var product = GetProduct(productId);
        var user = GetUser(userId);

        product.StockQuantity += quantity;
        _stockMovements.Add(new StockMovement(_stockMovements.Count + 1, productId, userId, MovementType.Income, quantity, "Приход"));

        LogMethodCall(nameof(RegisterIncome), $"Income: product={product.Name}, qty={quantity}, user={user.Login}, stock={product.StockQuantity}");
    }

    public Sale CreateSale(int sellerId, List<SaleDraftLine> saleDraftLines)
    {
        var seller = GetUser(sellerId);
        if (seller.Role != "Продавец" && seller.Role != "Менеджер")
        {
            throw new InvalidOperationException($"User '{seller.Login}' is not allowed to create sales.");
        }

        var lines = new List<SaleLine>();
        decimal total = 0m;

        foreach (var draftLine in saleDraftLines)
        {
            var product = GetProduct(draftLine.ProductId);
            StockRules.EnsureCanSell(product.StockQuantity, draftLine.Quantity, product.Name);

            var lineTotal = PricingCalculator.CalculateTotal(product.UnitPrice, draftLine.Quantity, draftLine.DiscountPercent);
            lines.Add(new SaleLine(lines.Count + 1, draftLine.ProductId, draftLine.Quantity, product.UnitPrice, draftLine.DiscountPercent, lineTotal));

            product.StockQuantity -= draftLine.Quantity;
            total += lineTotal;

            _stockMovements.Add(new StockMovement(
                _stockMovements.Count + 1, draftLine.ProductId, sellerId, MovementType.Sale, draftLine.Quantity,
                "Списание при продаже"));
        }

        var sale = new Sale(_sales.Count + 1, sellerId, DateTime.UtcNow, lines, decimal.Round(total, 2, MidpointRounding.AwayFromZero));
        _sales.Add(sale);

        LogMethodCall(nameof(CreateSale), $"Sale created: id={sale.Id}, seller={seller.Login}, lines={sale.Lines.Count}, total={sale.TotalAmount}");
        return sale;
    }

    public void PrintSaleDocument(int saleId)
    {
        var sale = _sales.First(s => s.Id == saleId);
        LogMethodCall(nameof(PrintSaleDocument), $"Print sale document for saleId={saleId}");
        Console.WriteLine($"Sale #{sale.Id}, date={sale.CreatedAt:yyyy-MM-dd HH:mm:ss}, total={sale.TotalAmount}");
    }

    public void WriteOffManual(int productId, int quantity, string reason, int managerId)
    {
        var manager = GetUser(managerId);
        if (manager.Role != "Менеджер")
        {
            throw new InvalidOperationException("Manual write-off can be done only by manager.");
        }

        var product = GetProduct(productId);
        StockRules.EnsureCanSell(product.StockQuantity, quantity, product.Name);
        product.StockQuantity -= quantity;

        _stockMovements.Add(new StockMovement(
            _stockMovements.Count + 1, productId, managerId, MovementType.ManualWriteOff, quantity, reason));

        LogMethodCall(nameof(WriteOffManual), $"Manual write-off: product={product.Name}, qty={quantity}, manager={manager.Login}, reason={reason}");
    }

    public void WriteOffAutomatic(int productId, int quantity, string reason)
    {
        var product = GetProduct(productId);
        StockRules.EnsureCanSell(product.StockQuantity, quantity, product.Name);
        product.StockQuantity -= quantity;

        _stockMovements.Add(new StockMovement(
            _stockMovements.Count + 1, productId, null, MovementType.AutomaticWriteOff, quantity, reason));

        LogMethodCall(nameof(WriteOffAutomatic), $"Automatic write-off: product={product.Name}, qty={quantity}, reason={reason}");
    }

    public void ShowCurrentStock()
    {
        LogMethodCall(nameof(ShowCurrentStock), "Current stock report");
        foreach (var product in _products)
        {
            Console.WriteLine($"{product.Name}: {product.StockQuantity} pcs");
        }
    }

    public void ShowStockMovementReport(DateTime from, DateTime to)
    {
        LogMethodCall(nameof(ShowStockMovementReport), $"Period from={from:u}, to={to:u}");
        var movements = _stockMovements.Where(m => m.CreatedAt >= from && m.CreatedAt <= to).ToList();
        Console.WriteLine($"Movements count: {movements.Count}");
    }

    public void ShowSalesTurnoverBySeller(DateTime from, DateTime to)
    {
        LogMethodCall(nameof(ShowSalesTurnoverBySeller), $"Period from={from:u}, to={to:u}");
        var salesBySeller = _sales
            .Where(s => s.CreatedAt >= from && s.CreatedAt <= to)
            .Select(s => (Seller: _users.First(u => u.Id == s.SellerId).Login, Total: s.TotalAmount));

        var turnover = ReportCalculator.CalculateTurnoverBySeller(salesBySeller);
        foreach (var row in turnover)
        {
            Console.WriteLine($"Turnover[{row.Key}] = {row.Value}");
        }
    }

    public void ShowLowStockProducts(int threshold)
    {
        LogMethodCall(nameof(ShowLowStockProducts), $"Threshold={threshold}");
        var lowStockProducts = _products.Where(p => p.StockQuantity <= threshold).ToList();
        foreach (var item in lowStockProducts)
        {
            Console.WriteLine($"LOW STOCK -> {item.Name}: {item.StockQuantity}");
        }
    }

    private Product GetProduct(int productId) => _products.First(p => p.Id == productId);
    private User GetUser(int userId) => _users.First(u => u.Id == userId);

    private void PrintMenu(User currentUser)
    {
        Console.WriteLine();
        Console.WriteLine($"--- Меню ({currentUser.Role}) ---");
        Console.WriteLine("1. Список категорий");
        Console.WriteLine("2. Добавить категорию");
        Console.WriteLine("3. Список поставщиков");
        Console.WriteLine("4. Добавить поставщика");
        Console.WriteLine("5. Список товаров");
        Console.WriteLine("6. Добавить товар");
        Console.WriteLine("7. Приход товара");
        Console.WriteLine("8. Продажа товара");
        Console.WriteLine("9. Показать текущие остатки");
        Console.WriteLine("10. Ручное списание (менеджер)");
        Console.WriteLine("11. Отчет по обороту продавцов (менеджер)");
        Console.WriteLine("12. Отчет по низким остаткам (менеджер)");
        Console.WriteLine("13. Запустить демо-сценарий");
        Console.WriteLine("14. Сменить пользователя");
        Console.WriteLine("15. Сравнение отчётов (последовательно vs Parallel)");
        Console.WriteLine("0. Выход");
    }

    private void ListCategories()
    {
        if (_categories.Count == 0)
        {
            Console.WriteLine("Категории отсутствуют.");
            return;
        }

        foreach (var category in _categories)
        {
            Console.WriteLine($"{category.Id}. {category.Name}");
        }
    }

    private void ListSuppliers()
    {
        if (_suppliers.Count == 0)
        {
            Console.WriteLine("Поставщики отсутствуют.");
            return;
        }

        foreach (var supplier in _suppliers)
        {
            Console.WriteLine($"{supplier.Id}. {supplier.Name} ({supplier.Phone})");
        }
    }

    private void ListProducts()
    {
        if (_products.Count == 0)
        {
            Console.WriteLine("Товары отсутствуют.");
            return;
        }

        foreach (var product in _products)
        {
            Console.WriteLine($"{product.Id}. {product.Name}, цена={product.UnitPrice}, остаток={product.StockQuantity}");
        }
    }

    private void CreateProductInteractive()
    {
        ListCategories();
        var categoryId = ReadInt("Id категории: ");
        ListSuppliers();
        var supplierId = ReadInt("Id поставщика: ");
        var name = ReadRequiredString("Название товара: ");
        var unitPrice = ReadDecimal("Цена: ");

        AddProduct(name, categoryId, supplierId, unitPrice);
    }

    private void RegisterIncomeInteractive(int userId)
    {
        ListProducts();
        var productId = ReadInt("Id товара: ");
        var qty = ReadInt("Количество прихода: ");
        RegisterIncome(productId, qty, userId);
    }

    private void CreateSaleInteractive(int sellerId)
    {
        ListProducts();
        var productId = ReadInt("Id товара: ");
        var qty = ReadInt("Количество: ");
        var discount = ReadDecimal("Скидка (%): ");

        var sale = CreateSale(sellerId, new List<SaleDraftLine> { new(productId, qty, discount) });
        PrintSaleDocument(sale.Id);
    }

    private void WriteOffManualInteractive(int managerId)
    {
        ListProducts();
        var productId = ReadInt("Id товара: ");
        var qty = ReadInt("Количество списания: ");
        var reason = ReadRequiredString("Причина: ");
        WriteOffManual(productId, qty, reason, managerId);
    }

    private static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("Значение не может быть пустым.");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var value))
            {
                return value;
            }

            Console.WriteLine("Введите корректное целое число.");
        }
    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out var value))
            {
                return value;
            }

            Console.WriteLine("Введите корректное число.");
        }
    }

    private void LogMethodCall(string methodName, string description)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        _logger.Info($"time={timestamp}; method={methodName}; details={description}");
    }

    private void LogMethodWarn(string methodName, string description)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        _logger.Warn($"time={timestamp}; method={methodName}; details={description}");
    }

    private void LogMethodError(string methodName, Exception ex, string description)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        _logger.Error($"time={timestamp}; method={methodName}; details={description}; error={ex.Message}", ex);
    }

    private void RunParallelBenchmark()
    {
        Console.WriteLine("Введите объем мок-данных (например 200000):");
        var count = ReadInt("records: ");
        if (count <= 0)
        {
            Console.WriteLine("Размер выборки должен быть больше 0.");
            return;
        }

        LogMethodCall(nameof(RunParallelBenchmark), $"Benchmark started with records={count}");
        var data = MockSalesDataFactory.Generate(count);
        var results = new List<ReportBenchmarkResult>();

        results.Add(Measure("Оборот по продавцам",
            () => ReportAlgorithms.TurnoverBySellerSequential(data),
            () => ReportAlgorithms.TurnoverBySellerParallel(data)));

        results.Add(Measure("Оборот по категориям",
            () => ReportAlgorithms.TurnoverByCategorySequential(data),
            () => ReportAlgorithms.TurnoverByCategoryParallel(data)));

        results.Add(Measure("Топ товаров по количеству",
            () => ReportAlgorithms.TopProductsByQuantitySequential(data),
            () => ReportAlgorithms.TopProductsByQuantityParallel(data)));

        Console.WriteLine();
        Console.WriteLine("Сравнение времени выполнения (мс):");
        Console.WriteLine("Алгоритм | Sequential | Parallel | Ускорение");
        foreach (var row in results)
        {
            Console.WriteLine($"{row.Algorithm} | {row.SequentialMs} | {row.ParallelMs} | {row.SpeedupX:F2}x");
        }

        LogMethodCall(nameof(RunParallelBenchmark), $"Benchmark finished with records={count}");
    }

    private static ReportBenchmarkResult Measure(string algorithm, Action sequential, Action parallel)
    {
        var sw = Stopwatch.StartNew();
        sequential();
        sw.Stop();
        var sequentialMs = sw.ElapsedMilliseconds;

        sw.Restart();
        parallel();
        sw.Stop();
        var parallelMs = sw.ElapsedMilliseconds;

        var speedup = parallelMs == 0 ? 0m : Math.Round((decimal)sequentialMs / parallelMs, 2, MidpointRounding.AwayFromZero);
        return new ReportBenchmarkResult
        {
            Algorithm = algorithm,
            SequentialMs = sequentialMs,
            ParallelMs = parallelMs,
            SpeedupX = speedup
        };
    }
}
