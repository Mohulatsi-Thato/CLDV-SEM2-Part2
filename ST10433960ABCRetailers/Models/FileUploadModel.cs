using ABCRetailers.Models;
using System.ComponentModel.DataAnnotations;

namespace ABCRetailers.Models;

public class FileUploadModel
{
    [Display(Name = "Search Customer")]
    public string? CustomerSearch { get; set; }

    [Display(Name = "Selected Customer")]
    public string? CustomerId { get; set; }

    // This will be auto-populated when customer is selected
    public List<Order>? CustomerOrders { get; set; }
}

public class InvoiceModel
{
    public Customer? Customer { get; set; }
    public Order? Order { get; set; }
    public Product? Product { get; set; }
    public string InvoiceContent { get; set; } = string.Empty;
}
