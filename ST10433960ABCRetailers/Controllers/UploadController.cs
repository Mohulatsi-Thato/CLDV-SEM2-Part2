using ABCRetailers.Models;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers;

public class UploadController : Controller
{
    private readonly IFunctionsApi _functionsApi;

    public UploadController(IFunctionsApi functionsApi)
    {
        _functionsApi = functionsApi;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> SearchCustomer(string customerSearch)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(customerSearch))
            {
                return Json(new { success = false, message = "Please enter a customer name or email to search." });
            }

            var customers = await _functionsApi.GetCustomersAsync();

            // Search by name or email
            var matchingCustomers = customers
                .Where(c => c.FirstName.Contains(customerSearch, StringComparison.OrdinalIgnoreCase) ||
                           c.LastName.Contains(customerSearch, StringComparison.OrdinalIgnoreCase) ||
                           c.Email.Contains(customerSearch, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!matchingCustomers.Any())
            {
                return Json(new { success = false, message = "No customers found matching your search." });
            }

            return Json(new { success = true, customers = matchingCustomers });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = $"Error searching customers: {ex.Message}" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> GetCustomerOrders(string customerId)
    {
        try
        {
            if (string.IsNullOrEmpty(customerId))
            {
                return Json(new { success = false, message = "Customer ID is required." });
            }

            var customer = await _functionsApi.GetCustomerAsync(customerId);
            if (customer == null)
            {
                return Json(new { success = false, message = "Customer not found." });
            }

            var orders = await _functionsApi.GetCustomerOrdersAsync(customerId);

            return Json(new
            {
                success = true,
                customer = customer,
                orders = orders
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = $"Error loading orders: {ex.Message}" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> GenerateInvoice(string customerId, string orderId)
    {
        try
        {
            if (string.IsNullOrEmpty(customerId) || string.IsNullOrEmpty(orderId))
            {
                return Json(new { success = false, message = "Customer and Order are required." });
            }

            // Get order details
            var order = await _functionsApi.GetOrderAsync(customerId, orderId);
            if (order == null)
            {
                return Json(new { success = false, message = "Order not found." });
            }

            // Get customer and product details
            var customer = await _functionsApi.GetCustomerAsync(customerId);
            var product = await _functionsApi.GetProductAsync(order.ProductId);

            // Generate professional invoice HTML
            var invoiceHtml = GenerateProfessionalInvoice(customer, order, product);

            return Json(new
            {
                success = true,
                invoiceHtml = invoiceHtml,
                customerName = $"{customer?.FirstName} {customer?.LastName}",
                orderNumber = order.Id,
                orderDate = order.CreatedAt.ToString("MMMM dd, yyyy"),
                totalAmount = order.TotalAmount.ToString("C")
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = $"Error generating invoice: {ex.Message}" });
        }
    }

    private string GenerateProfessionalInvoice(Customer customer, Order order, Product product)
    {
        // Safe order ID handling - don't substring if it's too short
        string invoiceNumber;
        if (order.Id.Length >= 8)
        {
            invoiceNumber = $"INV-{order.Id.Substring(0, 8).ToUpper()}";
        }
        else
        {
            invoiceNumber = $"INV-{order.Id.ToUpper()}";
        }

        var invoiceDate = DateTime.Now.ToString("MMMM dd, yyyy");
        var dueDate = DateTime.Now.AddDays(15).ToString("MMMM dd, yyyy");

        // Safe customer name handling
        string customerName = "Unknown Customer";
        if (customer != null)
        {
            customerName = $"{customer.FirstName} {customer.LastName}".Trim();
            if (string.IsNullOrEmpty(customerName))
                customerName = "Unknown Customer";
        }

        // Safe product name handling
        string productName = "Unknown Product";
        string productDescription = "No description available";
        decimal productPrice = 0;

        if (product != null)
        {
            productName = string.IsNullOrEmpty(product.Name) ? "Unknown Product" : product.Name;
            productDescription = string.IsNullOrEmpty(product.Description) ? "No description available" : product.Description;
            productPrice = product.Price;
        }

        return $@"
        <div class='invoice-container' style='max-width: 800px; margin: 0 auto; background: white; border: 2px solid #1a365d; border-radius: 10px; overflow: hidden;'>
            <!-- Invoice Header -->
            <div class='invoice-header' style='background: linear-gradient(135deg, #1a365d, #2d3748); color: white; padding: 30px; text-align: center;'>
                <h1 style='margin: 0; font-size: 2.5rem; font-weight: bold;'>ABC RETAILERS</h1>
                <p style='margin: 10px 0 0 0; font-size: 1.2rem; opacity: 0.9;'>PROOF OF PAYMENT INVOICE</p>
            </div>

            <!-- Invoice Info -->
            <div class='invoice-info' style='padding: 25px; background: #f7fafc; border-bottom: 1px solid #e2e8f0;'>
                <div style='display: grid; grid-template-columns: 1fr 1fr; gap: 20px;'>
                    <div>
                        <h3 style='color: #2d3748; margin-bottom: 15px; font-size: 1.1rem;'>BILL TO:</h3>
                        <p style='margin: 5px 0; font-weight: bold; font-size: 1.1rem;'>{customerName}</p>
                        <p style='margin: 5px 0; color: #4a5568;'>{customer?.Email ?? "No email"}</p>
                        <p style='margin: 5px 0; color: #4a5568;'>{customer?.Phone ?? "No phone"}</p>
                    </div>
                    <div style='text-align: right;'>
                        <table style='width: 100%; border-collapse: collapse;'>
                            <tr>
                                <td style='padding: 5px 0; text-align: right; color: #4a5568;'><strong>Invoice #:</strong></td>
                                <td style='padding: 5px 0; text-align: right; color: #2d3748;'>{invoiceNumber}</td>
                            </tr>
                            <tr>
                                <td style='padding: 5px 0; text-align: right; color: #4a5568;'><strong>Date:</strong></td>
                                <td style='padding: 5px 0; text-align: right; color: #2d3748;'>{invoiceDate}</td>
                            </tr>
                            <tr>
                                <td style='padding: 5px 0; text-align: right; color: #4a5568;'><strong>Due Date:</strong></td>
                                <td style='padding: 5px 0; text-align: right; color: #2d3748;'>{dueDate}</td>
                            </tr>
                            <tr>
                                <td style='padding: 5px 0; text-align: right; color: #4a5568;'><strong>Order #:</strong></td>
                                <td style='padding: 5px 0; text-align: right; color: #2d3748;'>{order.Id}</td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>

            <!-- Order Items -->
            <div class='invoice-items' style='padding: 25px;'>
                <h3 style='color: #2d3748; margin-bottom: 20px; font-size: 1.1rem;'>ORDER DETAILS</h3>
                <table style='width: 100%; border-collapse: collapse;'>
                    <thead>
                        <tr style='background: #edf2f7;'>
                            <th style='padding: 15px; text-align: left; border-bottom: 2px solid #e2e8f0; color: #2d3748;'>PRODUCT</th>
                            <th style='padding: 15px; text-align: center; border-bottom: 2px solid #e2e8f0; color: #2d3748;'>QUANTITY</th>
                            <th style='padding: 15px; text-align: right; border-bottom: 2px solid #e2e8f0; color: #2d3748;'>UNIT PRICE</th>
                            <th style='padding: 15px; text-align: right; border-bottom: 2px solid #e2e8f0; color: #2d3748;'>TOTAL</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td style='padding: 15px; border-bottom: 1px solid #e2e8f0;'>
                                <div>
                                    <strong style='color: #2d3748;'>{productName}</strong>
                                    <p style='margin: 5px 0 0 0; color: #718096; font-size: 0.9rem;'>{productDescription}</p>
                                </div>
                            </td>
                            <td style='padding: 15px; text-align: center; border-bottom: 1px solid #e2e8f0; color: #4a5568;'>{order.Quantity}</td>
                            <td style='padding: 15px; text-align: right; border-bottom: 1px solid #e2e8f0; color: #4a5568;'>{productPrice:C}</td>
                            <td style='padding: 15px; text-align: right; border-bottom: 1px solid #e2e8f0; color: #4a5568;'>{order.TotalAmount:C}</td>
                        </tr>
                    </tbody>
                </table>
            </div>

            <!-- Totals -->
            <div class='invoice-totals' style='padding: 25px; background: #f7fafc; border-top: 1px solid #e2e8f0;'>
                <div style='display: flex; justify-content: flex-end;'>
                    <div style='width: 300px;'>
                        <table style='width: 100%; border-collapse: collapse;'>
                            <tr>
                                <td style='padding: 10px; text-align: right; color: #4a5568;'><strong>Subtotal:</strong></td>
                                <td style='padding: 10px; text-align: right; color: #4a5568;'>{order.TotalAmount:C}</td>
                            </tr>
                            <tr>
                                <td style='padding: 10px; text-align: right; color: #4a5568;'><strong>Tax (0%):</strong></td>
                                <td style='padding: 10px; text-align: right; color: #4a5568;'>$0.00</td>
                            </tr>
                            <tr style='border-top: 2px solid #e2e8f0;'>
                                <td style='padding: 15px 10px; text-align: right; color: #2d3748; font-size: 1.2rem;'><strong>Total:</strong></td>
                                <td style='padding: 15px 10px; text-align: right; color: #2d3748; font-size: 1.2rem;'><strong>{order.TotalAmount:C}</strong></td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>

            <!-- Payment Status -->
            <div class='payment-status' style='padding: 25px; background: #c6f6d5; text-align: center;'>
                <div style='display: inline-flex; align-items: center; background: white; padding: 10px 25px; border-radius: 25px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                    <div style='width: 12px; height: 12px; background: #38a169; border-radius: 50%; margin-right: 10px;'></div>
                    <span style='color: #22543d; font-weight: bold; font-size: 1.1rem;'>PAYMENT RECEIVED - THANK YOU!</span>
                </div>
            </div>

            <!-- Footer -->
            <div class='invoice-footer' style='padding: 20px; background: #1a365d; color: white; text-align: center;'>
                <p style='margin: 5px 0; font-size: 0.9rem;'>ABC Retailers • 123 Business Street, City, State 12345</p>
                <p style='margin: 5px 0; font-size: 0.9rem;'>Phone: (123) 456-7890 • Email: info@abcretailers.com • www.abcretailers.com</p>
                <p style='margin: 10px 0 0 0; font-size: 0.8rem; opacity: 0.8;'>
                    This document serves as official proof of payment. Generated on {DateTime.Now:MMMM dd, yyyy 'at' h:mm tt}
                </p>
            </div>
        </div>
    ";
    }
}
