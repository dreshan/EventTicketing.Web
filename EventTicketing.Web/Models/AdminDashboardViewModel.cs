namespace EventTicketing.Web.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }

        public List<Order>? RecentOrders { get; set; }
        public List<User>? RecentUsers { get; set; }
    }
}
