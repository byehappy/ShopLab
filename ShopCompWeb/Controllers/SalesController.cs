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
public class SalesController : Controller
{
    private readonly SaleWorkflowService _sales;
    private readonly ShopCompDbContext _db;

    public SalesController(SaleWorkflowService sales, ShopCompDbContext db)
    {
        _sales = sales;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var products = await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);
        ViewBag.Products = new SelectList(products, "Id", "Name");
        return View(new SaleCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SaleCreateViewModel model, CancellationToken ct)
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
            var sale = await _sales.CreateCompletedSaleAsync(userId.Value, model.ProductId, model.Quantity, model.DiscountPercent, ct);
            TempData["Message"] = "Продажа проведена (статус Completed).";
            return RedirectToAction(nameof(Details), new { id = sale.Id });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var products = await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);
            ViewBag.Products = new SelectList(products, "Id", "Name");
            return View(model);
        }
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var sale = await _sales.GetSaleAsync(id, ct);
        if (sale is null)
        {
            return NotFound();
        }

        return View(sale);
    }
}
