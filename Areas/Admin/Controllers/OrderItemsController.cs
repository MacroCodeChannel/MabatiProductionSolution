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


namespace MabatiProductionSolution.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class OrderItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: OrderItems
        public async Task<IActionResult> Index()
        {
            var items = await _context.OrderItems
                .AsNoTracking()
                .Include(o => o.Item)
                .Include(o => o.Order)
                .Select(o => new OrderItemReadViewModel
                {
                    Id = o.Id,
                    OrderId = o.OrderId,
                    OrderNumber = o.Order.OrderNumber,
                    ItemId = o.ItemId,
                    ItemName = o.Item.Name,
                    Quantity = o.Quantity,
                    UnitPrice = o.UnitPrice,
                    Discount = o.Discount,
                    TotalPrice = o.TotalPrice
                })
                .ToListAsync();

            return View(items);
        }

        // GET: OrderItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = await _context.OrderItems
                .AsNoTracking()
                .Include(o => o.Item)
                .Include(o => o.Order)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (orderItem == null)
            {
                return NotFound();
            }

            return View(new OrderItemReadViewModel
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                OrderNumber = orderItem.Order.OrderNumber,
                ItemId = orderItem.ItemId,
                ItemName = orderItem.Item.Name,
                Quantity = orderItem.Quantity,
                UnitPrice = orderItem.UnitPrice,
                Discount = orderItem.Discount,
                TotalPrice = orderItem.TotalPrice
            });
        }

        // GET: OrderItems/Create
        public IActionResult Create()
        {
            ViewData["ItemId"] = new SelectList(_context.Items.OrderBy(i => i.Name), "Id", "Name");
            ViewData["OrderId"] = new SelectList(_context.Orders.OrderBy(o => o.OrderNumber), "Id", "OrderNumber");
            return View(new OrderItemFormViewModel());
        }

        // POST: OrderItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderItemFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var orderItem = new OrderItem
                {
                    OrderId = model.OrderId,
                    ItemId = model.ItemId,
                    Quantity = model.Quantity,
                    UnitPrice = model.UnitPrice,
                    Discount = model.Discount
                };

                _context.Add(orderItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ItemId"] = new SelectList(_context.Items.OrderBy(i => i.Name), "Id", "Name", model.ItemId);
            ViewData["OrderId"] = new SelectList(_context.Orders.OrderBy(o => o.OrderNumber), "Id", "OrderNumber", model.OrderId);
            return View(model);
        }

        // GET: OrderItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = await _context.OrderItems.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);
            if (orderItem == null)
            {
                return NotFound();
            }
            ViewData["ItemId"] = new SelectList(_context.Items.OrderBy(i => i.Name), "Id", "Name", orderItem.ItemId);
            ViewData["OrderId"] = new SelectList(_context.Orders.OrderBy(o => o.OrderNumber), "Id", "OrderNumber", orderItem.OrderId);
            return View(new OrderItemFormViewModel
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                ItemId = orderItem.ItemId,
                Quantity = orderItem.Quantity,
                UnitPrice = orderItem.UnitPrice,
                Discount = orderItem.Discount
            });
        }

        // POST: OrderItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OrderItemFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var orderItem = await _context.OrderItems.FindAsync(id);
            if (orderItem == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    orderItem.OrderId = model.OrderId;
                    orderItem.ItemId = model.ItemId;
                    orderItem.Quantity = model.Quantity;
                    orderItem.UnitPrice = model.UnitPrice;
                    orderItem.Discount = model.Discount;

                    _context.Update(orderItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderItemExists(orderItem.Id))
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
            ViewData["ItemId"] = new SelectList(_context.Items.OrderBy(i => i.Name), "Id", "Name", model.ItemId);
            ViewData["OrderId"] = new SelectList(_context.Orders.OrderBy(o => o.OrderNumber), "Id", "OrderNumber", model.OrderId);
            return View(model);
        }

        // GET: OrderItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = await _context.OrderItems
                .AsNoTracking()
                .Include(o => o.Item)
                .Include(o => o.Order)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (orderItem == null)
            {
                return NotFound();
            }

            return View(new OrderItemReadViewModel
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                OrderNumber = orderItem.Order.OrderNumber,
                ItemId = orderItem.ItemId,
                ItemName = orderItem.Item.Name,
                Quantity = orderItem.Quantity,
                UnitPrice = orderItem.UnitPrice,
                Discount = orderItem.Discount,
                TotalPrice = orderItem.TotalPrice
            });
        }

        // POST: OrderItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var orderItem = await _context.OrderItems.FindAsync(id);
            if (orderItem != null)
            {
                _context.OrderItems.Remove(orderItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderItemExists(int id)
        {
            return _context.OrderItems.Any(e => e.Id == id);
        }
    }
}
