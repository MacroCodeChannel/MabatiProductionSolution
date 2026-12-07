using MabatiProductionSolution.Areas.Admin.ViewModels;
using MabatiProductionSolution.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MabatiProductionSolution.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class DashaboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashaboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var agents = await _context.SaleAgents
                .AsNoTracking()
                .Select(a => new { a.Id, Name = a.FirstName + " " + a.LastName })
                .ToListAsync();

            var orderCountByAgent = await _context.Orders
                .AsNoTracking()
                .GroupBy(o => o.SaleAgentId)
                .Select(g => new { SaleAgentId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.SaleAgentId, x => x.Count);

            var invoiceCountByAgent = await _context.Invoices
                .AsNoTracking()
                .GroupBy(i => i.SaleAgentId)
                .Select(g => new { SaleAgentId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.SaleAgentId, x => x.Count);

            var deliveryCountByAgent = await _context.Deliveries
                .AsNoTracking()
                .GroupBy(d => d.SaleAgentId)
                .Select(g => new { SaleAgentId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.SaleAgentId, x => x.Count);

            var salesByAgent = await _context.Payments
                .AsNoTracking()
                .GroupBy(p => p.SaleAgentId)
                .Select(g => new { SaleAgentId = g.Key, Sales = g.Sum(x => x.AmountPaid) })
                .ToDictionaryAsync(x => x.SaleAgentId, x => x.Sales);

            var itemCategories = await _context.Items
                .AsNoTracking()
                .Include(i => i.ItemType)
                .GroupBy(i => i.ItemType.Description)
                .Select(g => new CategoryPointViewModel
                {
                    Name = g.Key,
                    Value = g.Count()
                })
                .OrderByDescending(x => x.Value)
                .ToListAsync();

            var vehicleDeliveryCounts = await _context.Deliveries
                .AsNoTracking()
                .Include(d => d.Vehicle)
                .GroupBy(d => d.Vehicle.Name)
                .Select(g => new CategoryPointViewModel
                {
                    Name = g.Key,
                    Value = g.Count()
                })
                .OrderByDescending(x => x.Value)
                .Take(8)
                .ToListAsync();

            var months = Enumerable.Range(0, 12)
                .Select(offset => DateTime.UtcNow.AddMonths(-11 + offset))
                .Select(d => new { d.Year, d.Month, Label = d.ToString("MMM yyyy") })
                .ToList();

            var orderByMonth = await _context.Orders
                .AsNoTracking()
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                .ToListAsync();

            var invoiceByMonth = await _context.Invoices
                .AsNoTracking()
                .GroupBy(i => new { i.InvoiceDate.Year, i.InvoiceDate.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                .ToListAsync();

            var paymentsByMonth = await _context.Payments
                .AsNoTracking()
                .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Amount = g.Sum(x => x.AmountPaid) })
                .ToListAsync();

            var deliveriesByMonth = await _context.Deliveries
                .AsNoTracking()
                .GroupBy(d => new { d.DeliveryDate.Year, d.DeliveryDate.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                .ToListAsync();

            var monthlyTrends = months.Select(m => new MonthlyTrendPointViewModel
            {
                Month = m.Label,
                Orders = orderByMonth.FirstOrDefault(x => x.Year == m.Year && x.Month == m.Month)?.Count ?? 0,
                Invoices = invoiceByMonth.FirstOrDefault(x => x.Year == m.Year && x.Month == m.Month)?.Count ?? 0,
                Deliveries = deliveriesByMonth.FirstOrDefault(x => x.Year == m.Year && x.Month == m.Month)?.Count ?? 0,
                Payments = paymentsByMonth.FirstOrDefault(x => x.Year == m.Year && x.Month == m.Month)?.Amount ?? 0m
            }).ToList();

            var agentPerformance = agents
                .Select(a => new AgentPerformancePointViewModel
                {
                    Name = a.Name,
                    Sales = salesByAgent.GetValueOrDefault(a.Id),
                    Orders = orderCountByAgent.GetValueOrDefault(a.Id),
                    Invoices = invoiceCountByAgent.GetValueOrDefault(a.Id),
                    Deliveries = deliveryCountByAgent.GetValueOrDefault(a.Id)
                })
                .OrderByDescending(a => a.Sales)
                .ToList();

            var vm = new DashboardViewModel
            {
                TotalAgents = await _context.SaleAgents.AsNoTracking().CountAsync(),
                TotalSales = await _context.Payments.AsNoTracking().SumAsync(p => (decimal?)p.AmountPaid) ?? 0m,
                TotalOrders = await _context.Orders.AsNoTracking().CountAsync(),
                TotalInvoices = await _context.Invoices.AsNoTracking().CountAsync(),
                TotalItems = await _context.Items.AsNoTracking().CountAsync(),
                ActiveItems = await _context.Items.AsNoTracking().CountAsync(i => i.Quantity > 0),
                TotalDeliveries = await _context.Deliveries.AsNoTracking().CountAsync(),
                ActiveDeliveries = await _context.Deliveries.AsNoTracking().CountAsync(d => d.IsActive),
                TotalVehicles = await _context.Vehicles.AsNoTracking().CountAsync(),
                TotalCustomers = await _context.Customers.AsNoTracking().CountAsync(),
                TotalVendors = await _context.Vendors.AsNoTracking().CountAsync(),
                TotalPayments = await _context.Payments.AsNoTracking().CountAsync(),
                ItemCategoryBreakdown = itemCategories,
                VehicleDeliveryBreakdown = vehicleDeliveryCounts,
                AgentPerformance = agentPerformance,
                MonthlyTrends = monthlyTrends
            };

            return View(vm);
        }
    }
}
