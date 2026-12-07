namespace MabatiProductionSolution.Areas.Admin.ViewModels;

public class DashboardViewModel
{
    public int TotalAgents { get; set; }
    public decimal TotalSales { get; set; }
    public int TotalOrders { get; set; }
    public int TotalInvoices { get; set; }
    public int TotalItems { get; set; }
    public int ActiveItems { get; set; }
    public int TotalDeliveries { get; set; }
    public int ActiveDeliveries { get; set; }
    public int TotalVehicles { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalVendors { get; set; }
    public int TotalPayments { get; set; }

    public List<CategoryPointViewModel> ItemCategoryBreakdown { get; set; } = [];
    public List<CategoryPointViewModel> VehicleDeliveryBreakdown { get; set; } = [];
    public List<AgentPerformancePointViewModel> AgentPerformance { get; set; } = [];
    public List<MonthlyTrendPointViewModel> MonthlyTrends { get; set; } = [];
}

public class CategoryPointViewModel
{
    public string Name { get; set; } = string.Empty;
    public int Value { get; set; }
}

public class AgentPerformancePointViewModel
{
    public string Name { get; set; } = string.Empty;
    public decimal Sales { get; set; }
    public int Orders { get; set; }
    public int Invoices { get; set; }
    public int Deliveries { get; set; }
}

public class MonthlyTrendPointViewModel
{
    public string Month { get; set; } = string.Empty;
    public int Orders { get; set; }
    public int Invoices { get; set; }
    public int Deliveries { get; set; }
    public decimal Payments { get; set; }
}
