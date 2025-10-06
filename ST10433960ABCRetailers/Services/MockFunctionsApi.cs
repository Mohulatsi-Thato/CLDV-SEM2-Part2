using ABCRetailers.Models;

namespace ABCRetailers.Services;

public class MockFunctionsApi : IFunctionsApi
{
    private readonly List<Customer> _customers = new();
    private readonly List<Product> _products = new();
    private readonly List<Order> _orders = new();
    private int _customerId = 1;
    private int _productId = 1;
    private int _orderId = 1;

    public MockFunctionsApi()
    {
        // Add sample data for testing
        _customers.Add(new Customer
        {
            Id = "1",
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@email.com",
            Phone = "123-456-7890",
            CreatedAt = DateTime.UtcNow
        });

        _customers.Add(new Customer
        {
            Id = "2",
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@email.com",
            Phone = "987-654-3210",
            CreatedAt = DateTime.UtcNow
        });

        _products.Add(new Product
        {
            Id = "1",
            Name = "Laptop",
            Description = "High-performance gaming laptop",
            Price = 999.99m,
            StockQuantity = 50,
            Category = "Electronics",
            CreatedAt = DateTime.UtcNow
        });

        _products.Add(new Product
        {
            Id = "2",
            Name = "Wireless Mouse",
            Description = "Ergonomic wireless mouse",
            Price = 29.99m,
            StockQuantity = 100,
            Category = "Accessories",
            CreatedAt = DateTime.UtcNow
        });

        _products.Add(new Product
        {
            Id = "3",
            Name = "Mechanical Keyboard",
            Description = "RGB mechanical keyboard",
            Price = 79.99m,
            StockQuantity = 25,
            Category = "Accessories",
            CreatedAt = DateTime.UtcNow
        });
    }

    // Customer methods
    public Task<List<Customer>> GetCustomersAsync() => Task.FromResult(_customers);

    public Task<Customer> GetCustomerAsync(string id) =>
        Task.FromResult(_customers.FirstOrDefault(c => c.Id == id));

    public Task<Customer> CreateCustomerAsync(Customer customer)
    {
        customer.Id = (++_customerId).ToString();
        customer.CreatedAt = DateTime.UtcNow;
        _customers.Add(customer);
        return Task.FromResult(customer);
    }

    public Task<Customer> UpdateCustomerAsync(string id, Customer customer)
    {
        var existing = _customers.FirstOrDefault(c => c.Id == id);
        if (existing != null)
        {
            existing.FirstName = customer.FirstName;
            existing.LastName = customer.LastName;
            existing.Email = customer.Email;
            existing.Phone = customer.Phone;
        }
        return Task.FromResult(existing);
    }

    public Task DeleteCustomerAsync(string id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer != null) _customers.Remove(customer);
        return Task.CompletedTask;
    }

    // Product methods
    public Task<List<Product>> GetProductsAsync() => Task.FromResult(_products);

    public Task<Product> GetProductAsync(string id) =>
        Task.FromResult(_products.FirstOrDefault(p => p.Id == id));

    public Task<Product> CreateProductAsync(Product product)
    {
        product.Id = (++_productId).ToString();
        product.CreatedAt = DateTime.UtcNow;
        _products.Add(product);
        return Task.FromResult(product);
    }

    public Task<Product> UpdateProductAsync(string id, Product product)
    {
        var existing = _products.FirstOrDefault(p => p.Id == id);
        if (existing != null)
        {
            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.StockQuantity = product.StockQuantity;
            existing.Category = product.Category;
        }
        return Task.FromResult(existing);
    }

    public Task DeleteProductAsync(string id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product != null) _products.Remove(product);
        return Task.CompletedTask;
    }

    // Order methods
    public Task<List<Order>> GetOrdersAsync() => Task.FromResult(_orders);

    public Task<Order> GetOrderAsync(string customerId, string orderId) =>
        Task.FromResult(_orders.FirstOrDefault(o => o.Id == orderId && o.CustomerId == customerId));

    public Task<List<Order>> GetCustomerOrdersAsync(string customerId) =>
        Task.FromResult(_orders.Where(o => o.CustomerId == customerId).ToList());

    public Task<Order> CreateOrderAsync(Order order)
    {
        order.Id = (++_orderId).ToString();
        order.CreatedAt = DateTime.UtcNow;
        order.Status = "Pending";
        _orders.Add(order);
        return Task.FromResult(order);
    }

    public Task<Order> UpdateOrderAsync(string customerId, string orderId, Order order)
    {
        var existing = _orders.FirstOrDefault(o => o.Id == orderId && o.CustomerId == customerId);
        if (existing != null)
        {
            existing.ProductId = order.ProductId;
            existing.Quantity = order.Quantity;
            existing.TotalAmount = order.TotalAmount;
            existing.Status = order.Status;
        }
        return Task.FromResult(existing);
    }

    public Task DeleteOrderAsync(string customerId, string orderId)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId && o.CustomerId == customerId);
        if (order != null) _orders.Remove(order);
        return Task.CompletedTask;
    }

    public Task<string> GetInvoiceAsync(string orderId)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null)
            return Task.FromResult("Invoice not available - order not found");

        return Task.FromResult($"""
            INVOICE #INV-{orderId}
            =====================
            Order ID: {orderId}
            Date: {DateTime.Now:yyyy-MM-dd}
            Status: Paid
            Total: {order.TotalAmount:C}
            
            Thank you for your business!
            ABC Retailers
            """);
    }
}