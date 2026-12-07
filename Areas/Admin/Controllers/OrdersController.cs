using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MabatiProductionSolution.Data;
using MabatiProductionSolution.Models;
using MabatiProductionSolution.Areas.Admin.ViewModels;
using System.Security.Claims;


namespace MabatiProductionSolution.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var items = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.SaleAgent)
                .Select(o => new OrderReadViewModel
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    OrderDate = o.OrderDate,
                    CustomerId = o.CustomerId,
                    CustomerName = o.Customer.Name,
                    SaleAgentId = o.SaleAgentId,
                    SaleAgentName = o.SaleAgent.FullName,
                    IsActive = o.IsActive,
                    CreatedOn = o.CreatedOn
                })
                .ToListAsync();

            return View(items);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.SaleAgent)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            var lineItems = await _context.OrderItems
                .AsNoTracking()
                .Include(oi => oi.Item)
                .Where(oi => oi.OrderId == order.Id)
                .Select(oi => new OrderItemReadViewModel
                {
                    Id = oi.Id,
                    OrderId = oi.OrderId,
                    OrderNumber = order.OrderNumber,
                    ItemId = oi.ItemId,
                    ItemName = oi.Item.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    Discount = oi.Discount,
                    TotalPrice = oi.TotalPrice
                })
                .ToListAsync();

            return View(new OrderReadViewModel
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                OrderDate = order.OrderDate,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer.Name,
                SaleAgentId = order.SaleAgentId,
                SaleAgentName = order.SaleAgent.FullName,
                IsActive = order.IsActive,
                LineItems = lineItems,
                CreatedOn = order.CreatedOn
            });
        }

        // GET: Orders/Create
        public async Task<IActionResult> Create()
        {
            await PopulateCreateLookupsAsync();
            return View(new OrderFormViewModel
            {
                OrderDate = DateTime.Today,
                LineItems = new List<OrderLineEntryViewModel> { new OrderLineEntryViewModel() }
            });
        }

        // POST: Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderFormViewModel model, bool createAnother = false)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return Challenge();
            }

            var lineItems = (model.LineItems ?? [])
                .Where(x => x.ItemId > 0 && x.Quantity > 0)
                .ToList();

            if (lineItems.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Add at least one valid order item.");
            }

            var openstatus = await _context.SystemCodeDetails
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.SystemCode.Code == "OrderStatus" && s.Code == "OPEN" && s.IsActive);



            model.OrderDate = DateTime.Now;
            if (ModelState.IsValid)
            {
                var order = new Order
                {
                    OrderNumber = model.OrderNumber,
                    Address = model.Address,
                    Destination = model.Destination,
                    OrderDate = model.OrderDate,
                    CustomerId = model.CustomerId,
                    SaleAgentId = model.SaleAgentId,
                    IsActive = true,
                    StatusId = openstatus.Id,
                    CreatedOn = DateTime.UtcNow,
                    CreatedById = currentUserId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedById = currentUserId
                };

                _context.Add(order);
                await _context.SaveChangesAsync();

                var selectedItemIds = lineItems.Select(x => x.ItemId).Distinct().ToList();
                var itemPriceMap = await _context.Items
                    .AsNoTracking()
                    .Where(i => selectedItemIds.Contains(i.Id))
                    .ToDictionaryAsync(i => i.Id, i => i.UnitPrice);

                var orderItems = lineItems
                    .Where(x => itemPriceMap.ContainsKey(x.ItemId))
                    .Select(x => new OrderItem
                    {
                        OrderId = order.Id,
                        ItemId = x.ItemId,
                        Quantity = x.Quantity,
                        UnitPrice = x.UnitPrice > 0 ? x.UnitPrice : itemPriceMap[x.ItemId],
                        Discount = x.Discount
                    })
                    .ToList();

                if (orderItems.Count == 0)
                {
                    _context.Orders.Remove(order);
                    await _context.SaveChangesAsync();
                    ModelState.AddModelError(string.Empty, "None of the selected items are valid.");
                }
                else
                {
                    _context.OrderItems.AddRange(orderItems);
                    await _context.SaveChangesAsync();

                    if (createAnother)
                    {
                        return RedirectToAction(nameof(Create));
                    }

                    return RedirectToAction(nameof(Index));
                }
            }

            if (model.LineItems == null || model.LineItems.Count == 0)
            {
                model.LineItems = new List<OrderLineEntryViewModel> { new OrderLineEntryViewModel() };
            }

            await PopulateCreateLookupsAsync(model.CustomerId, model.SaleAgentId);
            return View(model);
        }

       

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            var orderLines = await _context.OrderItems
                .AsNoTracking()
                .Where(x => x.OrderId == order.Id)
                .Select(x => new OrderLineEntryViewModel
                {
                    ItemId = x.ItemId,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    Discount = x.Discount
                })
                .ToListAsync();

            await PopulateCreateLookupsAsync(order.CustomerId, order.SaleAgentId);
            return View(new OrderFormViewModel
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                OrderDate = order.OrderDate,
                CustomerId = order.CustomerId,
                SaleAgentId = order.SaleAgentId,
                LineItems = orderLines.Count == 0 ? [new OrderLineEntryViewModel()] : orderLines
            });
        }

        // POST: Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OrderFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return Challenge();
            }

            var lineItems = (model.LineItems ?? [])
                .Where(x => x.ItemId > 0 && x.Quantity > 0)
                .ToList();

            if (lineItems.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Add at least one valid order item.");
            }

            var openstatus = await _context.SystemCodeDetails
             .AsNoTracking()
             .FirstOrDefaultAsync(s => s.SystemCode.Code == "OrderStatus" && s.Code == "OPEN" && s.IsActive);


            if (ModelState.IsValid)
            {
                try
                {
                    order.OrderNumber = model.OrderNumber;
                    order.OrderDate = model.OrderDate;
                    order.CustomerId = model.CustomerId;
                    order.SaleAgentId = model.SaleAgentId;
                    order.ModifiedOn = DateTime.UtcNow;
                    order.ModifiedById = currentUserId;
                    order.StatusId = openstatus.Id;

                    _context.Update(order);

                    var existingLines = await _context.OrderItems.Where(x => x.OrderId == order.Id).ToListAsync();
                    if (existingLines.Count != 0)
                    {
                        _context.OrderItems.RemoveRange(existingLines);
                    }

                    var selectedItemIds = lineItems.Select(x => x.ItemId).Distinct().ToList();
                    var itemPriceMap = await _context.Items
                        .AsNoTracking()
                        .Where(i => selectedItemIds.Contains(i.Id))
                        .ToDictionaryAsync(i => i.Id, i => i.UnitPrice);

                    var newLines = lineItems
                        .Where(x => itemPriceMap.ContainsKey(x.ItemId))
                        .Select(x => new OrderItem
                        {
                            OrderId = order.Id,
                            ItemId = x.ItemId,
                            Quantity = x.Quantity,
                            UnitPrice = x.UnitPrice > 0 ? x.UnitPrice : itemPriceMap[x.ItemId],
                            Discount = x.Discount
                        })
                        .ToList();

                    if (newLines.Count == 0)
                    {
                        ModelState.AddModelError(string.Empty, "None of the selected items are valid.");
                        await PopulateCreateLookupsAsync(model.CustomerId, model.SaleAgentId);
                        model.LineItems = model.LineItems?.Count > 0 ? model.LineItems : [new OrderLineEntryViewModel()];
                        return View(model);
                    }

                    _context.OrderItems.AddRange(newLines);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            model.LineItems = model.LineItems?.Count > 0 ? model.LineItems : [new OrderLineEntryViewModel()];
            await PopulateCreateLookupsAsync(model.CustomerId, model.SaleAgentId);
            return View(model);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.SaleAgent)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(new OrderReadViewModel
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                OrderDate = order.OrderDate,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer.Name,
                SaleAgentId = order.SaleAgentId,
                SaleAgentName = order.SaleAgent.FullName,
                IsActive = order.IsActive,
                CreatedOn = order.CreatedOn
            });
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCreateLookupsAsync(int? customerId = null, int? saleAgentId = null)
        {
            ViewData["CustomerId"] = new SelectList(
                await _context.Customers.AsNoTracking().OrderBy(c => c.Name).ToListAsync(),
                "Id",
                "Name",
                customerId);

            ViewData["SaleAgentId"] = new SelectList(
                await _context.SaleAgents.AsNoTracking().OrderBy(s => s.FirstName).ThenBy(s => s.LastName).ToListAsync(),
                "Id",
                "FullName",
                saleAgentId);

            ViewBag.ItemCatalog = await _context.Items
                .AsNoTracking()
                .OrderBy(i => i.Name)
                .Select(i => new { i.Id, i.Name, i.UnitPrice })
                .ToListAsync();
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}
