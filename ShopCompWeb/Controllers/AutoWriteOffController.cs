using Microsoft.AspNetCore.Mvc;
using ShopCompWeb.Filters;
using ShopCompWeb.Services;

namespace ShopCompWeb.Controllers;

[RequireLogin]
[RequireManager]
public class AutoWriteOffController : Controller
{
    private readonly AutoWriteOffService _service;

    public AutoWriteOffController(AutoWriteOffService service)
    {
        _service = service;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RunNow(CancellationToken ct)
    {
        var n = await _service.ApplyDemoRulesAsync(ct);
        TempData["Message"] = n == 0
            ? "Автосписание: нет подходящих товаров."
            : $"Автосписание: обработано позиций: {n}.";
        return RedirectToAction("Balances", "Stock");
    }
}
