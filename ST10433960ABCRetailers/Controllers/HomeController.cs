using ABCRetailers.Services;
using ABCRetailers.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers;

public class HomeController : Controller
{
    private readonly IFunctionsApi _functionsApi;

    public HomeController(IFunctionsApi functionsApi)
    {
        _functionsApi = functionsApi;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var viewModel = new HomeViewModel();

            // Get data from Functions API
            var customers = await _functionsApi.GetCustomersAsync();
            var products = await _functionsApi.GetProductsAsync();
            var orders = await _functionsApi.GetOrdersAsync();

            // Populate view model
            viewModel.CustomerCount = customers.Count;
            viewModel.ProductCount = products.Count;
            viewModel.OrderCount = orders.Count;
            viewModel.RecentOrders = orders.Take(5).ToList(); // Show latest 5 orders

            return View(viewModel);
        }
        catch (Exception ex)
        {
            // If there's an error (e.g., Functions not running), return empty view model
            var viewModel = new HomeViewModel
            {
                CustomerCount = 0,
                ProductCount = 0,
                OrderCount = 0,
                RecentOrders = new List<Models.Order>()
            };

            TempData["Error"] = "Unable to load dashboard data. Please ensure the Functions API is running.";
            return View(viewModel);
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();
    }
}