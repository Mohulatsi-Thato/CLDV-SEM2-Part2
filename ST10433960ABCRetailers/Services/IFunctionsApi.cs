using ABCRetailers.Models;

namespace ABCRetailers.Services;

public interface IFunctionsApi
{
    // Customer operations
    Task<List<Customer>> GetCustomersAsync();
    Task<Customer> GetCustomerAsync(string id);
    Task<Customer> CreateCustomerAsync(Customer customer);
    Task<Customer> UpdateCustomerAsync(string id, Customer customer);
    Task DeleteCustomerAsync(string id);

    // Product operations
    Task<List<Product>> GetProductsAsync();
    Task<Product> GetProductAsync(string id);
    Task<Product> CreateProductAsync(Product product);
    Task<Product> UpdateProductAsync(string id, Product product);
    Task DeleteProductAsync(string id);

    // Order operations
    Task<List<Order>> GetOrdersAsync();
    Task<Order> GetOrderAsync(string customerId, string orderId);
    Task<List<Order>> GetCustomerOrdersAsync(string customerId);
    Task<Order> CreateOrderAsync(Order order);
    Task<Order> UpdateOrderAsync(string customerId, string orderId, Order order);
    Task DeleteOrderAsync(string customerId, string orderId); // Add this line
    Task<string> GetInvoiceAsync(string orderId);
}