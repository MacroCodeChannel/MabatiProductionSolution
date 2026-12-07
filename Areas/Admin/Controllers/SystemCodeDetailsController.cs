
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MabatiProductionSolution.Models;
using MabatiProductionSolution.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using MabatiProductionSolution.Areas.Admin.ViewModels;
using System.Security.Claims;

[Area("Admin")]
public class SystemCodeDetailsController : Controller
{
    private readonly ApplicationDbContext _context;

    public SystemCodeDetailsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: SYSTEMCODEDETAILS
    public async Task<IActionResult> Index()    
    {
        var items = await _context.SystemCodeDetails
            .AsNoTracking()
            .Include(s => s.SystemCode)
            .Select(s => new SystemCodeDetailReadViewModel
            {
                Id = s.Id,
                SystemCodeId = s.SystemCodeId,
                SystemCodeDescription = s.SystemCode.Description,
                Code = s.Code,
                Description = s.Description,
                IsActive = s.IsActive,
                CreatedOn = s.CreatedOn
            })
            .ToListAsync();

        return View(items);
    }

    // GET: SYSTEMCODEDETAILS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var systemcodedetail = await _context.SystemCodeDetails
            .AsNoTracking()
            .Include(s => s.SystemCode)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (systemcodedetail == null)
        {
            return NotFound();
        }

        return View(new SystemCodeDetailReadViewModel
        {
            Id = systemcodedetail.Id,
            SystemCodeId = systemcodedetail.SystemCodeId,
            SystemCodeDescription = systemcodedetail.SystemCode.Description,
            Code = systemcodedetail.Code,
            Description = systemcodedetail.Description,
            IsActive = systemcodedetail.IsActive,
            CreatedOn = systemcodedetail.CreatedOn
        });
    }

    // GET: SYSTEMCODEDETAILS/Create
    public IActionResult Create()
    {
        ViewData["SystemCodeId"] = new SelectList(_context.SystemCodes.OrderBy(s => s.Description), "Id", "Description");
        return View(new SystemCodeDetailFormViewModel());
    }

    // POST: SYSTEMCODEDETAILS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SystemCodeDetailFormViewModel model)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        if (ModelState.IsValid)
        {
            var systemcodedetail = new SystemCodeDetail
            {
                SystemCodeId = model.SystemCodeId,
                Code = model.Code,
                Description = model.Description,
                IsActive = true,
                CreatedOn = DateTime.UtcNow,
                CreatedById = currentUserId,
                ModifiedOn = DateTime.UtcNow,
                ModifiedById = currentUserId
            };

            _context.Add(systemcodedetail);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["SystemCodeId"] = new SelectList(_context.SystemCodes.OrderBy(s => s.Description), "Id", "Description", model.SystemCodeId);
        return View(model);
    }

    // GET: SYSTEMCODEDETAILS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var systemcodedetail = await _context.SystemCodeDetails.FindAsync(id);
        if (systemcodedetail == null)
        {
            return NotFound();
        }

        var model = new SystemCodeDetailFormViewModel
        {
            Id = systemcodedetail.Id,
            SystemCodeId = systemcodedetail.SystemCodeId,
            Code = systemcodedetail.Code,
            Description = systemcodedetail.Description
        };

        ViewData["SystemCodeId"] = new SelectList(_context.SystemCodes.OrderBy(s => s.Description), "Id", "Description", systemcodedetail.SystemCodeId);
        return View(model);
    }

    // POST: SYSTEMCODEDETAILS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, SystemCodeDetailFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var systemcodedetail = await _context.SystemCodeDetails.FindAsync(id);
        if (systemcodedetail == null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        if (ModelState.IsValid)
        {
            try
            {
                systemcodedetail.SystemCodeId = model.SystemCodeId;
                systemcodedetail.Code = model.Code;
                systemcodedetail.Description = model.Description;
                systemcodedetail.ModifiedOn = DateTime.UtcNow;
                systemcodedetail.ModifiedById = currentUserId;

                _context.Update(systemcodedetail);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SystemCodeDetailExists(systemcodedetail.Id))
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
        ViewData["SystemCodeId"] = new SelectList(_context.SystemCodes.OrderBy(s => s.Description), "Id", "Description", model.SystemCodeId);
        return View(model);
    }

    // GET: SYSTEMCODEDETAILS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var systemcodedetail = await _context.SystemCodeDetails
            .AsNoTracking()
            .Include(s => s.SystemCode)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (systemcodedetail == null)
        {
            return NotFound();
        }

        return View(new SystemCodeDetailReadViewModel
        {
            Id = systemcodedetail.Id,
            SystemCodeId = systemcodedetail.SystemCodeId,
            SystemCodeDescription = systemcodedetail.SystemCode.Description,
            Code = systemcodedetail.Code,
            Description = systemcodedetail.Description,
            IsActive = systemcodedetail.IsActive,
            CreatedOn = systemcodedetail.CreatedOn
        });
    }

    // POST: SYSTEMCODEDETAILS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var systemcodedetail = await _context.SystemCodeDetails.FindAsync(id);
        if (systemcodedetail != null)
        {
            _context.SystemCodeDetails.Remove(systemcodedetail);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SystemCodeDetailExists(int? id)
    {
        return _context.SystemCodeDetails.Any(e => e.Id == id);
    }
}
