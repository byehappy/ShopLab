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
[RequireManager]
public class WriteOffController : Controller
{
    private readonly StockOperationsService _stock;
    private readonly ShopCompDbContext _db;

    public WriteOffController(StockOperationsService stock, ShopCompDbContext db)
    {
        _stock = stock;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Manual(CancellationToken ct)
    {
        var products = await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);
        ViewBag.Products = new SelectList(products, "Id", "Name");
        return View(new WriteOffViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Manual(WriteOffViewModel model, CancellationToken ct)
    {
        var userId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (userId is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            var products = await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);
            ViewBag.Products = new SelectList(products, "Id", "Name");
            return View(model);
        }

        try
        {
            await _stock.WriteOffManualAsync(model.ProductId, model.Quantity, model.Reason, userId.Value, ct);
            TempData["Message"] = "Ручное списание выполнено.";
            return RedirectToAction("Balances", "Stock");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var products = await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);
            ViewBag.Products = new SelectList(products, "Id", "Name");
            return View(model);
        }
    }
}
