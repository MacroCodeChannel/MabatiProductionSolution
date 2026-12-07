
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MabatiProductionSolution.Models;
using MabatiProductionSolution.Data;
using MabatiProductionSolution.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[Area("Admin")]
public class VendorsController : Controller
{
    private readonly ApplicationDbContext _context;

    public VendorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: VENDORS
    public async Task<IActionResult> Index(string? searchTerm, bool? isActive, string sortBy = "name", string sortDir = "asc", int page = 1, int pageSize = 10)
    {
        sortBy ??= "name";
        sortDir ??= "asc";
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

        var query = _context.Vendors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(v =>
                v.Name.Contains(term) ||
                v.EmailAddress.Contains(term) ||
                v.PhoneNumber.Contains(term) ||
                (v.PINNumber ?? string.Empty).Contains(term));
        }

        if (isActive.HasValue)
        {
            query = query.Where(v => v.IsActive == isActive.Value);
        }

        var isDesc = sortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy.ToLowerInvariant(), isDesc) switch
        {
            ("email", false) => query.OrderBy(v => v.EmailAddress),
            ("email", true) => query.OrderByDescending(v => v.EmailAddress),
            ("createdon", false) => query.OrderBy(v => v.CreatedOn),
            ("createdon", true) => query.OrderByDescending(v => v.CreatedOn),
            ("status", false) => query.OrderBy(v => v.IsActive),
            ("status", true) => query.OrderByDescending(v => v.IsActive),
            (_, false) => query.OrderBy(v => v.Name),
            _ => query.OrderByDescending(v => v.Name)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new VendorListItemViewModel
            {
                Id = v.Id,
                Name = v.Name,
                PhoneNumber = v.PhoneNumber,
                EmailAddress = v.EmailAddress,
                PhysicalAddress = v.PhysicalAddress ?? string.Empty,
                PINNumber = v.PINNumber ?? string.Empty,
                IsActive = v.IsActive,
                CreatedOn = v.CreatedOn
            })
            .ToListAsync();

        var vm = new VendorIndexViewModel
        {
            SearchTerm = searchTerm,
            IsActive = isActive,
            SortBy = sortBy,
            SortDir = isDesc ? "desc" : "asc",
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items
        };

        return View(vm);
    }

    // GET: VENDORS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vendor = await _context.Vendors
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (vendor == null)
        {
            return NotFound();
        }

        return View(new VendorDetailsViewModel
        {
            Id = vendor.Id,
            Name = vendor.Name,
            PhoneNumber = vendor.PhoneNumber,
            EmailAddress = vendor.EmailAddress,
            PhysicalAddress = vendor.PhysicalAddress ?? string.Empty,
            PINNumber = vendor.PINNumber ?? string.Empty,
            IsActive = vendor.IsActive,
            CreatedOn = vendor.CreatedOn
        });
    }

    // GET: VENDORS/Create
    [Authorize]
    public IActionResult Create()
    {
        return View(new VendorFormViewModel());
    }

    // POST: VENDORS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(VendorFormViewModel model)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        var activestatus = await _context.SystemCodeDetails
         .AsNoTracking()
         .FirstOrDefaultAsync(s => s.SystemCode.Code == "VendorStatus" && s.Code == "ACTIVE" && s.IsActive);


        if (ModelState.IsValid)
        {
            var vendor = new Vendor
            {
                Name = model.Name,
                PhoneNumber = model.PhoneNumber,
                EmailAddress = model.EmailAddress,
                PhysicalAddress = model.PhysicalAddress,
                PINNumber = model.PINNumber,
                IsActive = true,
                CreatedOn = DateTime.UtcNow,
                CreatedById = currentUserId,
                ModifiedOn = DateTime.UtcNow,
                ModifiedById = currentUserId,
                StatusId = activestatus.Id
            };

            _context.Add(vendor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    // GET: VENDORS/Edit/5
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor == null)
        {
            return NotFound();
        }

        var model = new VendorFormViewModel
        {
            Id = vendor.Id,
            Name = vendor.Name,
            PhoneNumber = vendor.PhoneNumber,
            EmailAddress = vendor.EmailAddress,
            PhysicalAddress = vendor.PhysicalAddress ?? string.Empty,
            PINNumber = vendor.PINNumber ?? string.Empty
        };

        return View(model);
    }

    // POST: VENDORS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Edit(int? id, VendorFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor == null)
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
         .FirstOrDefaultAsync(s => s.SystemCode.Code == "VendorStatus" && s.Code == "ACTIVE" && s.IsActive);


        if (ModelState.IsValid)
        {
            try
            {
                vendor.Name = model.Name;
                vendor.PhoneNumber = model.PhoneNumber;
                vendor.EmailAddress = model.EmailAddress;
                vendor.PhysicalAddress = model.PhysicalAddress;
                vendor.PINNumber = model.PINNumber;
                vendor.ModifiedOn = DateTime.UtcNow;
                vendor.ModifiedById = currentUserId;
                vendor.StatusId = activestatus.Id;

                _context.Update(vendor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VendorExists(vendor.Id))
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

    // GET: VENDORS/Delete/5
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vendor = await _context.Vendors
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (vendor == null)
        {
            return NotFound();
        }

        return View(new VendorDetailsViewModel
        {
            Id = vendor.Id,
            Name = vendor.Name,
            PhoneNumber = vendor.PhoneNumber,
            EmailAddress = vendor.EmailAddress,
            PhysicalAddress = vendor.PhysicalAddress ?? string.Empty,
            PINNumber = vendor.PINNumber ?? string.Empty,
            IsActive = vendor.IsActive,
            CreatedOn = vendor.CreatedOn
        });
    }

    // POST: VENDORS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor != null)
        {
            _context.Vendors.Remove(vendor);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool VendorExists(int? id)
    {
        return _context.Vendors.Any(e => e.Id == id);
    }
}
