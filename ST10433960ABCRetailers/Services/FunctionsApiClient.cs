using System.Text;
using System.Text.Json;
using ABCRetailers.Models;

namespace ABCRetailers.Services;

public class FunctionsApiClient : IFunctionsApi
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public FunctionsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    // Customer operations
    public async Task<List<Customer>> GetCustomersAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("customers");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Customer>>(content, _jsonOptions) ?? new List<Customer>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting customers: {ex.Message}");
            return new List<Customer>();
        }
    }

    public async Task<Customer> GetCustomerAsync(string id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"customers/{id}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Customer>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting customer {id}: {ex.Message}");
            return null;
        }
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        try
        {
            var json = JsonSerializer.Serialize(customer, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("customers", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Customer>(responseContent, _jsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating customer: {ex.Message}");
            throw;
        }
    }

    public async Task<Customer> UpdateCustomerAsync(string id, Customer customer)
    {
        try
        {
            var json = JsonSerializer.Serialize(customer, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"customers/{id}", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Customer>(responseContent, _jsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating customer {id}: {ex.Message}");
            throw;
        }
    }

    public async Task DeleteCustomerAsync(string id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"customers/{id}");
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting customer {id}: {ex.Message}");
            throw;
        }
    }

    // Product operations
    public async Task<List<Product>> GetProductsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("products");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Product>>(content, _jsonOptions) ?? new List<Product>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting products: {ex.Message}");
            return new List<Product>();
        }
    }

    public async Task<Product> GetProductAsync(string id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"products/{id}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Product>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting product {id}: {ex.Message}");
            return null;
        }
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        try
        {
            var json = JsonSerializer.Serialize(product, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("products", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Product>(responseContent, _jsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating product: {ex.Message}");
            throw;
        }
    }

    public async Task<Product> UpdateProductAsync(string id, Product product)
    {
        try
        {
            var json = JsonSerializer.Serialize(product, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"products/{id}", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Product>(responseContent, _jsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating product {id}: {ex.Message}");
            throw;
        }
    }

    public async Task DeleteProductAsync(string id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"products/{id}");
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting product {id}: {ex.Message}");
            throw;
        }
    }

    // Order operations

    // Add this method to your FunctionsApiClient class
    public async Task DeleteOrderAsync(string customerId, string orderId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"orders/{customerId}/{orderId}");
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting order {orderId} for customer {customerId}: {ex.Message}");
            throw;
        }
    }

    // Also add the UpdateOrderAsync method if it's missing:
    public async Task<Order> UpdateOrderAsync(string customerId, string orderId, Order order)
    {
        try
        {
            var json = JsonSerializer.Serialize(order, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"orders/{customerId}/{orderId}", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Order>(responseContent, _jsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating order {orderId}: {ex.Message}");
            throw;
        }
    }
    public async Task<List<Order>> GetOrdersAsync()
    {
        try
        {
            // Since we don't have a direct "get all orders" endpoint,
            // we'll get all customers and then get their orders
            var customers = await GetCustomersAsync();
            var allOrders = new List<Order>();

            foreach (var customer in customers)
            {
                var customerOrders = await GetCustomerOrdersAsync(customer.Id);
                allOrders.AddRange(customerOrders);
            }

            return allOrders;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting orders: {ex.Message}");
            return new List<Order>();
        }
    }

    public async Task<Order> GetOrderAsync(string customerId, string orderId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"orders/{customerId}/{orderId}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Order>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting order {orderId} for customer {customerId}: {ex.Message}");
            return null;
        }
    }

    public async Task<List<Order>> GetCustomerOrdersAsync(string customerId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"customers/{customerId}/orders");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Order>>(content, _jsonOptions) ?? new List<Order>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting orders for customer {customerId}: {ex.Message}");
            return new List<Order>();
        }
    }

    public async Task<Order> CreateOrderAsync(Order order)
    {
        try
        {
            var json = JsonSerializer.Serialize(order, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("orders", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Order>(responseContent, _jsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating order: {ex.Message}");
            throw;
        }
    }

    public async Task<string> GetInvoiceAsync(string orderId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"invoices/{orderId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            return "Invoice not available";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting invoice for order {orderId}: {ex.Message}");
            return "Error retrieving invoice";
        }
    }
}