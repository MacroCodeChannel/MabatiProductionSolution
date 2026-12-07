
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MabatiProductionSolution.Models;
using MabatiProductionSolution.Data;
using MabatiProductionSolution.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


[Area("Admin")]
public class CoilsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CoilsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, int? vendorId, bool? isActive, string sortBy = "createdOn", string sortDir = "desc", int page = 1, int pageSize = 10)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

        var query = _context.Coils
            .AsNoTracking()
            .Include(c => c.Vendor)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(c =>
                c.CoilNumber.Contains(term) ||
                c.BatchNumber.Contains(term) ||
                c.CoilMaterial.Contains(term));
        }

        if (vendorId.HasValue)
        {
            query = query.Where(c => c.VendorId == vendorId.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(c => c.IsActive == isActive.Value);
        }

        var isDesc = sortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy.ToLowerInvariant(), isDesc) switch
        {
            ("coilnumber", false) => query.OrderBy(c => c.CoilNumber),
            ("coilnumber", true) => query.OrderByDescending(c => c.CoilNumber),
            ("material", false) => query.OrderBy(c => c.CoilMaterial),
            ("material", true) => query.OrderByDescending(c => c.CoilMaterial),
            ("cost", false) => query.OrderBy(c => c.TotalCost),
            ("cost", true) => query.OrderByDescending(c => c.TotalCost),
            ("status", false) => query.OrderBy(c => c.IsActive),
            ("status", true) => query.OrderByDescending(c => c.IsActive),
            ("createdon", false) => query.OrderBy(c => c.CreatedOn),
            _ => query.OrderByDescending(c => c.CreatedOn)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CoilListItemViewModel
            {
                Id = c.Id,
                CoilNumber = c.CoilNumber,
                CoilMaterial = c.CoilMaterial,
                Thickness = c.Thickness,
                BatchNumber = c.BatchNumber,
                ReceivedWeightKg = c.ReceivedWeightKg,
                TotalCost = c.TotalCost,
                ExpiryDate = c.ExpiryDate,
                VendorId = c.VendorId,
                VendorName = c.Vendor.Name,
                IsActive = c.IsActive,
                CreatedOn = c.CreatedOn
            })
            .ToListAsync();

        var vendorOptions = await _context.Vendors
            .AsNoTracking()
            .OrderBy(v => v.Name)
            .Select(v => new SelectListItem(v.Name, v.Id.ToString()))
            .ToListAsync();

        var vm = new CoilIndexViewModel
        {
            SearchTerm = searchTerm,
            VendorId = vendorId,
            IsActive = isActive,
            SortBy = sortBy,
            SortDir = isDesc ? "desc" : "asc",
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items,
            VendorOptions = vendorOptions
        };

        return View(vm);
    }

    // GET: COILS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var coil = await _context.Coils
            .Include(c => c.Vendor)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (coil == null)
        {
            return NotFound();
        }

        return View(new CoilDetailsViewModel
        {
            Id = coil.Id,
            CoilNumber = coil.CoilNumber,
            CoilMaterial = coil.CoilMaterial,
            Thickness = coil.Thickness,
            BatchNumber = coil.BatchNumber,
            ReceivedWeightKg = coil.ReceivedWeightKg,
            TotalCost = coil.TotalCost,
            ExpiryDate = coil.ExpiryDate,
            VendorId = coil.VendorId,
            VendorName = coil.Vendor.Name,
            IsActive = coil.IsActive,
            CreatedOn = coil.CreatedOn
        });
    }

    // GET: COILS/Create
    [Authorize]
    public async Task<IActionResult> Create()
    {
        return View(await BuildCoilFormViewModelAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(CoilFormViewModel model)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        var activestatus = await _context.SystemCodeDetails
      .AsNoTracking()
      .FirstOrDefaultAsync(s => s.SystemCode.Code == "CoilsStatus" && s.Code == "ACTIVE" && s.IsActive);



        if (ModelState.IsValid)
        {
            var coil = new Coil
            {
                CoilNumber = model.CoilNumber,
                CoilMaterial = model.CoilMaterial,
                Thickness = model.Thickness,
                BatchNumber = model.BatchNumber,
                ReceivedWeightKg = model.ReceivedWeightKg,
                TotalCost = model.TotalCost,
                ExpiryDate = model.ExpiryDate,
                VendorId = model.VendorId,
                IsActive = true,
                CreatedOn = DateTime.UtcNow,
                CreatedById = currentUserId,
                ModifiedOn = DateTime.UtcNow,
                ModifiedById = currentUserId,
                StatusId = activestatus.Id
            };

            _context.Add(coil);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        model.VendorOptions = await GetVendorOptionsAsync();
        return View(model);
    }

    // GET: COILS/Edit/5
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var coil = await _context.Coils
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
        if (coil == null)
        {
            return NotFound();
        }

        var model = new CoilFormViewModel
        {
            Id = coil.Id,
            CoilNumber = coil.CoilNumber,
            CoilMaterial = coil.CoilMaterial,
            Thickness = coil.Thickness,
            BatchNumber = coil.BatchNumber,
            ReceivedWeightKg = coil.ReceivedWeightKg,
            TotalCost = coil.TotalCost,
            ExpiryDate = coil.ExpiryDate,
            VendorId = coil.VendorId,
            VendorOptions = await GetVendorOptionsAsync()
        };

        return View(model);
    }

    // POST: COILS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Edit(int? id, CoilFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var coil = await _context.Coils.FindAsync(id);
        if (coil == null)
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
         .FirstOrDefaultAsync(s => s.SystemCode.Code == "CoilsStatus" && s.Code == "ACTIVE" && s.IsActive);


        if (ModelState.IsValid)
        {
            try
            {
                coil.CoilNumber = model.CoilNumber;
                coil.CoilMaterial = model.CoilMaterial;
                coil.Thickness = model.Thickness;
                coil.BatchNumber = model.BatchNumber;
                coil.ReceivedWeightKg = model.ReceivedWeightKg;
                coil.TotalCost = model.TotalCost;
                coil.ExpiryDate = model.ExpiryDate;
                coil.VendorId = model.VendorId;
                coil.ModifiedOn = DateTime.UtcNow;
                coil.ModifiedById = currentUserId;
                coil.StatusId = activestatus.Id;

                _context.Update(coil);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CoilExists(coil.Id))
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

        model.VendorOptions = await GetVendorOptionsAsync();
        return View(model);
    }

    // GET: COILS/Delete/5
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var coil = await _context.Coils
            .Include(c => c.Vendor)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (coil == null)
        {
            return NotFound();
        }

        return View(new CoilDetailsViewModel
        {
            Id = coil.Id,
            CoilNumber = coil.CoilNumber,
            CoilMaterial = coil.CoilMaterial,
            Thickness = coil.Thickness,
            BatchNumber = coil.BatchNumber,
            ReceivedWeightKg = coil.ReceivedWeightKg,
            TotalCost = coil.TotalCost,
            ExpiryDate = coil.ExpiryDate,
            VendorId = coil.VendorId,
            VendorName = coil.Vendor.Name,
            IsActive = coil.IsActive,
            CreatedOn = coil.CreatedOn
        });
    }

    // POST: COILS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var coil = await _context.Coils.FindAsync(id);
        if (coil != null)
        {
            _context.Coils.Remove(coil);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CoilExists(int? id)
    {
        return _context.Coils.Any(e => e.Id == id);
    }

    private async Task<CoilFormViewModel> BuildCoilFormViewModelAsync()
    {
        return new CoilFormViewModel
        {
            VendorOptions = await GetVendorOptionsAsync()
        };
    }

    private Task<List<SelectListItem>> GetVendorOptionsAsync()
    {
        return _context.Vendors
            .AsNoTracking()
            .OrderBy(v => v.Name)
            .Select(v => new SelectListItem(v.Name, v.Id.ToString()))
            .ToListAsync();
    }
}
