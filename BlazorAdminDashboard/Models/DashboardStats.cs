namespace BlazorAdminDashboard.Models
{
    public class DashboardStats
    {
        public int TotalUsers { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }

        public List<MonthlyStat> MonthlyStats { get; set; } = new();
    }

    public class MonthlyStat
    {
        public string Month { get; set; }
        public int Users { get; set; }
        public int Orders { get; set; }
        public decimal Revenue { get; set; }
    }
}
