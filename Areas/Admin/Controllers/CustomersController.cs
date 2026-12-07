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
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .Select(c => new CustomerReadViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    PhoneNumber = c.PhoneNumber,
                    EmailAddress = c.EmailAddress,
                    Address = c.Address,
                    PINNumber = c.PINNumber,
                    IsActive = c.IsActive,
                    CreatedOn = c.CreatedOn
                })
                .ToListAsync();

            return View(customers);
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(new CustomerReadViewModel
            {
                Id = customer.Id,
                Name = customer.Name,
                PhoneNumber = customer.PhoneNumber,
                EmailAddress = customer.EmailAddress,
                Address = customer.Address,
                PINNumber = customer.PINNumber,
                IsActive = customer.IsActive,
                CreatedOn = customer.CreatedOn
            });
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View(new CustomerFormViewModel());
        }

        // POST: Customers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerFormViewModel model)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return Challenge();
            }



            var activestatus = await _context.SystemCodeDetails
             .AsNoTracking()
             .FirstOrDefaultAsync(s => s.SystemCode.Code == "CustomerStatus" && s.Code == "ACTIVE" && s.IsActive);


            if (ModelState.IsValid)
            {
                var customer = new Customer
                {
                    Name = model.Name,
                    PhoneNumber = model.PhoneNumber,
                    EmailAddress = model.EmailAddress,
                    Address = model.Address,
                    PINNumber = model.PINNumber,
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow,
                    CreatedById = currentUserId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedById = currentUserId,
                    StatusId = activestatus.Id
                };

                _context.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(new CustomerFormViewModel
            {
                Id = customer.Id,
                Name = customer.Name,
                PhoneNumber = customer.PhoneNumber,
                EmailAddress = customer.EmailAddress,
                Address = customer.Address,
                PINNumber = customer.PINNumber
            });
        }

        // POST: Customers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CustomerFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return Challenge();
            }


            var activestatus = await _context.SystemCodeDetails
           .AsNoTracking()
           .FirstOrDefaultAsync(s => s.SystemCode.Code == "CustomerStatus" && s.Code == "ACTIVE" && s.IsActive);


            if (ModelState.IsValid)
            {
                try
                {
                    customer.Name = model.Name;
                    customer.PhoneNumber = model.PhoneNumber;
                    customer.EmailAddress = model.EmailAddress;
                    customer.Address = model.Address;
                    customer.PINNumber = model.PINNumber;
                    customer.ModifiedOn = DateTime.UtcNow;
                    customer.ModifiedById = currentUserId;
                    customer.StatusId = activestatus.Id;

                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.Id))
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

            return View(model);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(new CustomerReadViewModel
            {
                Id = customer.Id,
                Name = customer.Name,
                PhoneNumber = customer.PhoneNumber,
                EmailAddress = customer.EmailAddress,
                Address = customer.Address,
                PINNumber = customer.PINNumber,
                IsActive = customer.IsActive,
                CreatedOn = customer.CreatedOn
            });
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.Id == id);
        }
    }
}
