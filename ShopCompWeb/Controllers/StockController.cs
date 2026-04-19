using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShopCompWeb.Data;
using ShopCompWeb.Filters;
using ShopCompWeb.Infrastructure;
using ShopCompWeb.Models;
using ShopCompWeb.Services;

namespace ShopCompWeb.Controllers;

[RequireLogin]
public class StockController : Controller
{
    private readonly StockOperationsService _stock;
    private readonly ShopCompDbContext _db;

    public StockController(StockOperationsService stock, ShopCompDbContext db)
    {
        _stock = stock;
        _db = db;
    }

    public async Task<IActionResult> Balances(CancellationToken ct)
    {
        return View(await _stock.GetBalancesAsync(ct));
    }

    [HttpGet]
    public async Task<IActionResult> Income(CancellationToken ct)
    {
        var products = await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);
        var suppliers = await _db.Suppliers.AsNoTracking().OrderBy(s => s.Name).ToListAsync(ct);
        ViewBag.Products = new SelectList(products, "Id", "Name");
        ViewBag.Suppliers = new SelectList(suppliers, "Id", "Name");
        return View(new IncomeViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Income(IncomeViewModel model, CancellationToken ct)
    {
        var userId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (userId is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            var products = await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);
            var suppliers = await _db.Suppliers.AsNoTracking().OrderBy(s => s.Name).ToListAsync(ct);
            ViewBag.Products = new SelectList(products, "Id", "Name");
            ViewBag.Suppliers = new SelectList(suppliers, "Id", "Name");
            return View(model);
        }

        try
        {
            await _stock.RegisterIncomeAsync(model.ProductId, model.Quantity, userId.Value, model.SupplierId, ct);
            TempData["Message"] = "Приход зарегистрирован.";
            return RedirectToAction(nameof(Balances));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var products = await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);
            var suppliers = await _db.Suppliers.AsNoTracking().OrderBy(s => s.Name).ToListAsync(ct);
            ViewBag.Products = new SelectList(products, "Id", "Name");
            ViewBag.Suppliers = new SelectList(suppliers, "Id", "Name");
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Movements()
    {
        return View(new StockMovementsViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Movements(StockMovementsViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (fromUtc, toUtcExclusive) = LocalDateRange.ToUtcHalfOpenRange(model.From, model.To);
        ViewBag.Movements = await _stock.GetMovementsAsync(fromUtc, toUtcExclusive, ct);
        return View(model);
    }
}
