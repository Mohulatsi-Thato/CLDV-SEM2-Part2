using System.ComponentModel.DataAnnotations;
using ABCRetailers.Models;

namespace ABCRetailers.ViewModels;

public class OrderCreateViewModel
{
    [Required(ErrorMessage = "Please select a customer")]
    [Display(Name = "Customer")]
    public string CustomerId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a product")]
    [Display(Name = "Product")]
    public string ProductId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter quantity")]
    [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000")]
    public int Quantity { get; set; } = 1;

    // Navigation properties for dropdowns
    public List<Customer>? Customers { get; set; }
    public List<Product>? Products { get; set; }

    // Computed property for display
    public decimal TotalAmount
    {
        get
        {
            if (Products == null || string.IsNullOrEmpty(ProductId))
                return 0;

            var selectedProduct = Products.FirstOrDefault(p => p.Id == ProductId);
            return (selectedProduct?.Price ?? 0) * Quantity;
        }
    }
}