using ABCRetailers.Models;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers;

public class ProductController : Controller
{
    private readonly IFunctionsApi _functionsApi;

    // Correct spelling: FunctionsApiClient (with 'n')
    public ProductController(IFunctionsApi functionsApi)
    {
        _functionsApi = functionsApi;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var products = await _functionsApi.GetProductsAsync();
            return View(products);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error loading products: {ex.Message}";
            return View(new List<Product>());
        }
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        try
        {
            if (ModelState.IsValid)
            {
                await _functionsApi.CreateProductAsync(product);
                TempData["Success"] = "Product created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error creating product: {ex.Message}";
            return View(product);
        }
    }

    public async Task<IActionResult> Edit(string id)
    {
        try
        {
            var product = await _functionsApi.GetProductAsync(id);
            if (product == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error loading product: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Product product)
    {
        try
        {
            if (ModelState.IsValid)
            {
                await _functionsApi.UpdateProductAsync(id, product);
                TempData["Success"] = "Product updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error updating product: {ex.Message}";
            return View(product);
        }
    }

    public async Task<IActionResult> Details(string id)
    {
        try
        {
            var product = await _functionsApi.GetProductAsync(id);
            if (product == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error loading product details: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            await _functionsApi.DeleteProductAsync(id);
            TempData["Success"] = "Product deleted successfully!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error deleting product: {ex.Message}";
        }
        return RedirectToAction(nameof(Index));
    }
}