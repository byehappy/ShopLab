using Microsoft.AspNetCore.Mvc;
using ShopCompWeb.Data.Entities;
using ShopCompWeb.Filters;
using ShopCompWeb.Models;
using ShopCompWeb.Services;

namespace ShopCompWeb.Controllers;

[RequireLogin]
public class SuppliersController : Controller
{
    private readonly CatalogService _catalog;

    public SuppliersController(CatalogService catalog)
    {
        _catalog = catalog;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        return View(await _catalog.GetSuppliersAsync(ct));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new SupplierFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplierFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _catalog.AddSupplierAsync(model.Name, model.Phone, model.Email, model.Address, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var s = await _catalog.GetSupplierAsync(id, ct);
        if (s is null)
        {
            return NotFound();
        }

        return View(new SupplierFormViewModel
        {
            Id = id,
            Name = s.Name,
            Phone = s.Phone,
            Email = s.Email,
            Address = s.Address
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SupplierFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _catalog.UpdateSupplierAsync(id, model.Name, model.Phone, model.Email, model.Address, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var s = await _catalog.GetSupplierAsync(id, ct);
        if (s is null)
        {
            return NotFound();
        }

        return View(s);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var err = await _catalog.TryDeleteSupplierAsync(id, ct);
        if (err is not null)
        {
            TempData["Error"] = err;
            return RedirectToAction(nameof(Index));
        }

        TempData["Message"] = "Поставщик удалён.";
        return RedirectToAction(nameof(Index));
    }
}
