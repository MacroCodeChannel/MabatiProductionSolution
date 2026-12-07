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
    public class VehiclesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VehiclesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Vehicles
        public async Task<IActionResult> Index()
        {
            var items = await _context.Vehicles
                .AsNoTracking()
                .Include(v => v.Vendor)
                .Select(v => new VehicleReadViewModel
                {
                    Id = v.Id,
                    Name = v.Name,
                    RegistrationNumber = v.RegistrationNumber,
                    ChassisNumber = v.ChassisNumber,
                    EngineNumber = v.EngineNumber,
                    IsActive = v.IsActive,
                    ModelType = v.ModelType,
                    VendorId = v.VendorId,
                    VendorName = v.Vendor != null ? v.Vendor.Name : string.Empty,
                    CreatedOn = v.CreatedOn
                })
                .ToListAsync();

            return View(items);
        }

        // GET: Vehicles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles
                .AsNoTracking()
                .Include(v => v.Vendor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicle == null)
            {
                return NotFound();
            }

            return View(new VehicleReadViewModel
            {
                Id = vehicle.Id,
                Name = vehicle.Name,
                RegistrationNumber = vehicle.RegistrationNumber,
                ChassisNumber = vehicle.ChassisNumber,
                EngineNumber = vehicle.EngineNumber,
                IsActive = vehicle.IsActive,
                ModelType = vehicle.ModelType,
                VendorId = vehicle.VendorId,
                VendorName = vehicle.Vendor != null ? vehicle.Vendor.Name : string.Empty,
                CreatedOn = vehicle.CreatedOn
            });
        }

        // GET: Vehicles/Create
        public IActionResult Create()
        {
            ViewData["VendorId"] = new SelectList(_context.Vendors.OrderBy(v => v.Name), "Id", "Name");
            return View(new VehicleFormViewModel());
        }

        // POST: Vehicles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VehicleFormViewModel model)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return Challenge();
            }

            var active = await _context.SystemCodeDetails
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SystemCode.Code == "VehicleStatus" && s.Code == "ACTIVE" && s.IsActive);

            if (ModelState.IsValid)
            {
                var vehicle = new Vehicle
                {
                    Name = model.Name,
                    RegistrationNumber = model.RegistrationNumber,
                    ChassisNumber = model.ChassisNumber,
                    EngineNumber = model.EngineNumber,
                    ModelType = model.ModelType,
                    VendorId = model.VendorId,
                    IsActive = true,
                    StatusId = active.Id,
                    CreatedOn = DateTime.UtcNow,
                    CreatedById = currentUserId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedById = currentUserId
                };

                _context.Add(vehicle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["VendorId"] = new SelectList(_context.Vendors.OrderBy(v => v.Name), "Id", "Name", model.VendorId);
            return View(model);
        }

        // GET: Vehicles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
            {
                return NotFound();
            }
            ViewData["VendorId"] = new SelectList(_context.Vendors.OrderBy(v => v.Name), "Id", "Name", vehicle.VendorId);
            return View(new VehicleFormViewModel
            {
                Id = vehicle.Id,
                Name = vehicle.Name,
                RegistrationNumber = vehicle.RegistrationNumber,
                ChassisNumber = vehicle.ChassisNumber,
                EngineNumber = vehicle.EngineNumber,
                ModelType = vehicle.ModelType,
                VendorId = vehicle.VendorId
            });
        }

        // POST: Vehicles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VehicleFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return Challenge();
            }

            var active = await _context.SystemCodeDetails
          .AsNoTracking()
          .FirstOrDefaultAsync(s => s.SystemCode.Code == "VehicleStatus" && s.Code == "ACTIVE" && s.IsActive);


            if (ModelState.IsValid)
            {
                try
                {
                    vehicle.Name = model.Name;
                    vehicle.RegistrationNumber = model.RegistrationNumber;
                    vehicle.ChassisNumber = model.ChassisNumber;
                    vehicle.EngineNumber = model.EngineNumber;
                    vehicle.ModelType = model.ModelType;
                    vehicle.VendorId = model.VendorId;
                    vehicle.StatusId = active.Id;
                    vehicle.ModifiedOn = DateTime.UtcNow;
                    vehicle.ModifiedById = currentUserId;

                    _context.Update(vehicle);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VehicleExists(vehicle.Id))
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
            ViewData["VendorId"] = new SelectList(_context.Vendors.OrderBy(v => v.Name), "Id", "Name", model.VendorId);
            return View(model);
        }

        // GET: Vehicles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles
                .AsNoTracking()
                .Include(v => v.Vendor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicle == null)
            {
                return NotFound();
            }

            return View(new VehicleReadViewModel
            {
                Id = vehicle.Id,
                Name = vehicle.Name,
                RegistrationNumber = vehicle.RegistrationNumber,
                ChassisNumber = vehicle.ChassisNumber,
                EngineNumber = vehicle.EngineNumber,
                IsActive = vehicle.IsActive,
                ModelType = vehicle.ModelType,
                VendorId = vehicle.VendorId,
                VendorName = vehicle.Vendor != null ? vehicle.Vendor.Name : string.Empty,
                CreatedOn = vehicle.CreatedOn
            });
        }

        // POST: Vehicles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle != null)
            {
                _context.Vehicles.Remove(vehicle);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VehicleExists(int id)
        {
            return _context.Vehicles.Any(e => e.Id == id);
        }
    }
}
