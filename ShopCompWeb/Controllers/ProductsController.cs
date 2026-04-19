using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShopCompWeb.Data.Entities;
using ShopCompWeb.Filters;
using ShopCompWeb.Models;
using ShopCompWeb.Services;

namespace ShopCompWeb.Controllers;

[RequireLogin]
public class ProductsController : Controller
{
    private readonly ProductService _products;
    private readonly CatalogService _catalog;

    public ProductsController(ProductService products, CatalogService catalog)
    {
        _products = products;
        _catalog = catalog;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? categoryId, string? search, CancellationToken ct)
    {
        var list = await _products.GetProductsFilteredAsync(categoryId, search, ct);
        var categories = await _catalog.GetCategoriesAsync(ct);
        var filterItems = new List<SelectListItem>
        {
            new() { Text = "Все категории", Value = "", Selected = categoryId is null }
        };
        filterItems.AddRange(categories.Select(c => new SelectListItem(c.Name, c.Id.ToString(), categoryId == c.Id)));
        ViewBag.CategoryFilter = filterItems;
        return View(new ProductsIndexViewModel
        {
            Products = list,
            CategoryId = categoryId,
            Search = search
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await FillListsAsync(ct);
        return View(new ProductFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await FillListsAsync(ct);
            return View(model);
        }

        try
        {
            await _products.AddProductAsync(
                model.Name, model.Sku, model.CategoryId, model.SupplierId, model.SalePrice,
                model.LowStockThreshold, model.ParticipateInAutoWriteOff, ct);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await FillListsAsync(ct);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var p = await _products.GetProductAsync(id, ct);
        if (p is null)
        {
            return NotFound();
        }

        await FillListsAsync(ct);
        return View(new ProductFormViewModel
        {
            Id = id,
            Name = p.Name,
            Sku = p.Sku,
            CategoryId = p.CategoryId,
            SupplierId = p.SupplierId,
            SalePrice = p.SalePrice,
            LowStockThreshold = p.LowStockThreshold,
            ParticipateInAutoWriteOff = p.ParticipateInAutoWriteOff
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await FillListsAsync(ct);
            return View(model);
        }

        try
        {
            await _products.UpdateProductAsync(
                id, model.Name, model.Sku, model.CategoryId, model.SupplierId, model.SalePrice,
                model.LowStockThreshold, model.ParticipateInAutoWriteOff, ct);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await FillListsAsync(ct);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var p = await _products.GetProductAsync(id, ct);
        if (p is null)
        {
            return NotFound();
        }

        return View(p);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var err = await _products.TryDeleteProductAsync(id, ct);
        if (err is not null)
        {
            TempData["Error"] = err;
            return RedirectToAction(nameof(Index));
        }

        TempData["Message"] = "Товар удалён.";
        return RedirectToAction(nameof(Index));
    }

    private async Task FillListsAsync(CancellationToken ct)
    {
        var categories = await _catalog.GetCategoriesAsync(ct);
        var suppliers = await _catalog.GetSuppliersAsync(ct);
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
        ViewBag.Suppliers = new SelectList(suppliers, "Id", "Name");
    }
}
