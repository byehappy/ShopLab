using Microsoft.AspNetCore.Mvc;
using ShopCompWeb.Filters;
using ShopCompWeb.Infrastructure;
using ShopCompWeb.Models;
using ShopCompWeb.Services;

namespace ShopCompWeb.Controllers;

[RequireLogin]
[RequireManager]
public class ReportsController : Controller
{
    private readonly ReportService _reports;

    public ReportsController(ReportService reports)
    {
        _reports = reports;
    }

    [HttpGet]
    public IActionResult Turnover()
    {
        return View(new TurnoverReportViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Turnover(TurnoverReportViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (fromUtc, toUtcExclusive) = LocalDateRange.ToUtcHalfOpenRange(model.From, model.To);
        ViewBag.Turnover = await _reports.GetTurnoverBySellerAsync(fromUtc, toUtcExclusive, ct);
        return View(model);
    }

    [HttpGet]
    public IActionResult LowStock()
    {
        return View(new LowStockReportViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LowStock(LowStockReportViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        ViewBag.Products = await _reports.GetLowStockAsync(model.Threshold, ct);
        return View(model);
    }
}
