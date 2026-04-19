using Microsoft.AspNetCore.Mvc;
using ShopCompWeb.Data.Entities;
using ShopCompWeb.Filters;
using ShopCompWeb.Models;
using ShopCompWeb.Services;

namespace ShopCompWeb.Controllers;

[RequireLogin]
public class CategoriesController : Controller
{
    private readonly CatalogService _catalog;

    public CategoriesController(CatalogService catalog)
    {
        _catalog = catalog;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var list = await _catalog.GetCategoriesAsync(ct);
        return View(list);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _catalog.AddCategoryAsync(model.Name, model.Description, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var c = await _catalog.GetCategoryAsync(id, ct);
        if (c is null)
        {
            return NotFound();
        }

        return View(new CategoryFormViewModel { Id = id, Name = c.Name, Description = c.Description });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _catalog.UpdateCategoryAsync(id, model.Name, model.Description, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var c = await _catalog.GetCategoryAsync(id, ct);
        if (c is null)
        {
            return NotFound();
        }

        return View(c);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var err = await _catalog.TryDeleteCategoryAsync(id, ct);
        if (err is not null)
        {
            TempData["Error"] = err;
            return RedirectToAction(nameof(Index));
        }

        TempData["Message"] = "Категория удалена.";
        return RedirectToAction(nameof(Index));
    }
}
