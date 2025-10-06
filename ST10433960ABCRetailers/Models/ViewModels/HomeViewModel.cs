using ABCRetailers.Models;

namespace ABCRetailers.ViewModels;

public class HomeViewModel
{
    public int CustomerCount { get; set; }
    public int ProductCount { get; set; }
    public int OrderCount { get; set; }
    public List<Order> RecentOrders { get; set; } = new List<Order>();

    // Additional properties for dashboard
    public decimal TotalRevenue => RecentOrders.Sum(o => o.TotalAmount);
    public int PendingOrders => RecentOrders.Count(o => o.Status == "Pending");
    public int CompletedOrders => RecentOrders.Count(o => o.Status == "Completed");
}