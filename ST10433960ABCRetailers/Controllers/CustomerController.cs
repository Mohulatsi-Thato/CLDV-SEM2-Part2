using ABCRetailers.Models;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers;

public class CustomerController : Controller
{
    private readonly IFunctionsApi _functionsApi;

    public CustomerController(IFunctionsApi functionsApi)
    {
        _functionsApi = functionsApi;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _functionsApi.GetCustomersAsync();
        return View(customers);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer customer)
    {
        if (ModelState.IsValid)
        {
            await _functionsApi.CreateCustomerAsync(customer);
            return RedirectToAction(nameof(Index));
        }
        return View(customer);
    }

    public async Task<IActionResult> Edit(string id)
    {
        var customer = await _functionsApi.GetCustomerAsync(id);
        if (customer == null)
        {
            return NotFound();
        }
        return View(customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Customer customer)
    {
        if (ModelState.IsValid)
        {
            await _functionsApi.UpdateCustomerAsync(id, customer);
            return RedirectToAction(nameof(Index));
        }
        return View(customer);
    }

    public async Task<IActionResult> Details(string id)
    {
        var customer = await _functionsApi.GetCustomerAsync(id);
        if (customer == null)
        {
            return NotFound();
        }

        var orders = await _functionsApi.GetCustomerOrdersAsync(id);
        ViewBag.Orders = orders;

        return View(customer);
    }
}