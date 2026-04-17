using log4net;
using Moq;
using ShopLab.App.Services;
using ShopLab.App.Models;

namespace ShopLab.Tests;

[TestFixture]
public class ShopServiceTests
{
    private Mock<ILog> _loggerMock = null!;
    private ShopService _service = null!;

    [SetUp]
    public void Setup()
    {
        _loggerMock = new Mock<ILog>();
        _service = new ShopService(_loggerMock.Object);
        _service.InitializeSampleData();
    }

    [Test]
    public void AddCategory_WithValidName_ReturnsCreatedCategoryAndWritesInfoLog()
    {
        var category = _service.AddCategory("Мониторы");

        Assert.That(category.Name, Is.EqualTo("Мониторы"));
        _loggerMock.Verify(
            l => l.Info(It.Is<object>(o => o.ToString()!.Contains("method=AddCategory"))),
            Times.AtLeastOnce);
    }

    [Test]
    public void AddCategory_WithEmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _service.AddCategory("   "));
    }

    [Test]
    public void Authorize_WithInvalidCredentials_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => _service.Authorize("unknown", "Продавец"));
    }

    [Test]
    public void CreateSale_WithValidData_DecreasesStockAndReturnsSale()
    {
        var category = _service.AddCategory("Аксессуары");
        var supplier = _service.AddSupplier("Test Supplier", "+7-999-000-00-00");
        var product = _service.AddProduct("USB Hub", category.Id, supplier.Id, 1000m);

        _service.RegisterIncome(product.Id, 10, 2);

        var sale = _service.CreateSale(1, new List<SaleDraftLine> { new(product.Id, 3, 10m) });

        Assert.That(sale.TotalAmount, Is.EqualTo(2700m));
        Assert.That(product.StockQuantity, Is.EqualTo(7));
    }

    [Test]
    public void CreateSale_WithInsufficientStock_ThrowsInvalidOperationException()
    {
        var category = _service.AddCategory("Кабели");
        var supplier = _service.AddSupplier("Cable Supplier", "+7-999-111-00-00");
        var product = _service.AddProduct("HDMI 2.1", category.Id, supplier.Id, 800m);
        _service.RegisterIncome(product.Id, 1, 2);

        Assert.Throws<InvalidOperationException>(() =>
            _service.CreateSale(1, new List<SaleDraftLine> { new(product.Id, 2, 0m) }));
    }

    [Test]
    public void WriteOffManual_WithSellerId_ThrowsInvalidOperationException()
    {
        var category = _service.AddCategory("Расходники");
        var supplier = _service.AddSupplier("Consumables Supplier", "+7-999-222-00-00");
        var product = _service.AddProduct("Cleaning kit", category.Id, supplier.Id, 500m);
        _service.RegisterIncome(product.Id, 4, 2);

        Assert.Throws<InvalidOperationException>(() =>
            _service.WriteOffManual(product.Id, 1, "Test", 1));
    }
}
