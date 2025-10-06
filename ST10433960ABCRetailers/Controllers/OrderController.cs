using ABCRetailers.Models;
using ABCRetailers.Services;
using ABCRetailers.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers;

public class OrderController : Controller
{
    private readonly IFunctionsApi _functionsApi;

    public OrderController(IFunctionsApi functionsApi)
    {
        _functionsApi = functionsApi;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var orders = await _functionsApi.GetOrdersAsync();
            return View(orders);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error loading orders: {ex.Message}";
            return View(new List<Order>());
        }
    }

    public async Task<IActionResult> Create()
    {
        try
        {
            var viewModel = new OrderCreateViewModel
            {
                Customers = await _functionsApi.GetCustomersAsync(),
                Products = await _functionsApi.GetProductsAsync()
            };

            return View(viewModel);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error loading order form: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderCreateViewModel viewModel)
    {
        Console.WriteLine("=== ORDER CREATE POST STARTED ===");
        Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

        // Log model state errors
        if (!ModelState.IsValid)
        {
            Console.WriteLine("ModelState errors:");
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine($" - {error.ErrorMessage}");
            }
        }

        Console.WriteLine($"CustomerId: {viewModel.CustomerId}");
        Console.WriteLine($"ProductId: {viewModel.ProductId}");
        Console.WriteLine($"Quantity: {viewModel.Quantity}");

        try
        {
            if (ModelState.IsValid)
            {
                Console.WriteLine("Model is valid, creating order...");

                // Get the selected product to calculate total amount
                var products = await _functionsApi.GetProductsAsync();
                var selectedProduct = products.FirstOrDefault(p => p.Id == viewModel.ProductId);

                if (selectedProduct == null)
                {
                    Console.WriteLine("Selected product not found!");
                    ModelState.AddModelError("ProductId", "Selected product not found.");
                }
                else
                {
                    Console.WriteLine($"Found product: {selectedProduct.Name}, Price: {selectedProduct.Price}");
                }

                // Get the selected customer
                var customers = await _functionsApi.GetCustomersAsync();
                var selectedCustomer = customers.FirstOrDefault(c => c.Id == viewModel.CustomerId);

                if (selectedCustomer == null)
                {
                    Console.WriteLine("Selected customer not found!");
                    ModelState.AddModelError("CustomerId", "Selected customer not found.");
                }
                else
                {
                    Console.WriteLine($"Found customer: {selectedCustomer.FirstName} {selectedCustomer.LastName}");
                }

                // If we have both customer and product, create the order
                if (selectedCustomer != null && selectedProduct != null)
                {
                    var order = new Order
                    {
                        CustomerId = viewModel.CustomerId,
                        ProductId = viewModel.ProductId,
                        Quantity = viewModel.Quantity,
                        TotalAmount = selectedProduct.Price * viewModel.Quantity,
                        Status = "Pending",
                        CreatedAt = DateTime.UtcNow
                    };

                    Console.WriteLine($"Creating order: Customer={order.CustomerId}, Product={order.ProductId}, Quantity={order.Quantity}, Total={order.TotalAmount}");

                    var createdOrder = await _functionsApi.CreateOrderAsync(order);

                    if (createdOrder != null)
                    {
                        Console.WriteLine($"Order created successfully! ID: {createdOrder.Id}");
                        TempData["Success"] = $"Order created successfully! Order ID: {createdOrder.Id}";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        Console.WriteLine("Order creation returned null!");
                        TempData["Error"] = "Failed to create order. Please try again.";
                    }
                }
            }
            else
            {
                Console.WriteLine("ModelState is invalid - returning to form");
            }

            // Reload dropdown data
            Console.WriteLine("Reloading dropdown data...");
            viewModel.Products = await _functionsApi.GetProductsAsync();
            viewModel.Customers = await _functionsApi.GetCustomersAsync();

            Console.WriteLine($"Reloaded {viewModel.Customers?.Count} customers and {viewModel.Products?.Count} products");
            Console.WriteLine("=== ORDER CREATE POST ENDED ===");

            return View(viewModel);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"EXCEPTION: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");

            TempData["Error"] = $"Error creating order: {ex.Message}";
            viewModel.Products = await _functionsApi.GetProductsAsync();
            viewModel.Customers = await _functionsApi.GetCustomersAsync();
            return View(viewModel);
        }
    }

    public async Task<IActionResult> Details(string customerId, string orderId)
    {
        try
        {
            var order = await _functionsApi.GetOrderAsync(customerId, orderId);
            if (order == null)
            {
                TempData["Error"] = "Order not found.";
                return RedirectToAction(nameof(Index));
            }

            // Get customer and product details
            var customer = await _functionsApi.GetCustomerAsync(order.CustomerId);
            var product = await _functionsApi.GetProductAsync(order.ProductId);
            var invoice = await _functionsApi.GetInvoiceAsync(order.Id);

            ViewBag.Customer = customer;
            ViewBag.Product = product;
            ViewBag.Invoice = invoice;

            return View(order);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error loading order details: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Edit(string customerId, string orderId)
    {
        try
        {
            var order = await _functionsApi.GetOrderAsync(customerId, orderId);
            if (order == null)
            {
                TempData["Error"] = "Order not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(order);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error loading order for editing: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string customerId, string orderId, Order order)
    {
        try
        {
            if (ModelState.IsValid)
            {
                await _functionsApi.UpdateOrderAsync(customerId, orderId, order);
                TempData["Success"] = "Order updated successfully!";
                return RedirectToAction(nameof(Details), new { customerId, orderId });
            }
            return View(order);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error updating order: {ex.Message}";
            return View(order);
        }
    }

    public async Task<IActionResult> Delete(string customerId, string orderId)
    {
        try
        {
            var order = await _functionsApi.GetOrderAsync(customerId, orderId);
            if (order == null)
            {
                TempData["Error"] = "Order not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(order);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error loading order for deletion: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string customerId, string orderId, IFormCollection collection)
    {
        try
        {
            await _functionsApi.DeleteOrderAsync(customerId, orderId);
            TempData["Success"] = "Order deleted successfully!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error deleting order: {ex.Message}";
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> GetProductPrice(string productId)
    {
        try
        {
            var product = await _functionsApi.GetProductAsync(productId);
            if (product != null)
            {
                return Json(new { price = product.Price, stock = product.StockQuantity });
            }
            return Json(new { price = 0, stock = 0 });
        }
        catch
        {
            return Json(new { price = 0, stock = 0 });
        }
    }
}