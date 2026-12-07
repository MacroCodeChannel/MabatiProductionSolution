
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MabatiProductionSolution.Models;
using MabatiProductionSolution.Data;
using MabatiProductionSolution.Areas.Admin.ViewModels;
using System.Security.Claims;

[Area("Admin")]
public class SystemCodesController : Controller
{
    private readonly ApplicationDbContext _context;

    public SystemCodesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: SYSTEMCODES
    public async Task<IActionResult> Index()    
    {
        var items = await _context.SystemCodes
            .AsNoTracking()
            .Select(s => new SystemCodeReadViewModel
            {
                Id = s.Id,
                Code = s.Code,
                Description = s.Description,
                IsActive = s.IsActive,
                CreatedOn = s.CreatedOn
            })
            .ToListAsync();

        return View(items);
    }

    // GET: SYSTEMCODES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var systemcode = await _context.SystemCodes.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (systemcode == null)
        {
            return NotFound();
        }

        return View(new SystemCodeReadViewModel
        {
            Id = systemcode.Id,
            Code = systemcode.Code,
            Description = systemcode.Description,
            IsActive = systemcode.IsActive,
            CreatedOn = systemcode.CreatedOn
        });
    }

    // GET: SYSTEMCODES/Create
    public IActionResult Create()
    {
        return View(new SystemCodeFormViewModel());
    }

    // POST: SYSTEMCODES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SystemCodeFormViewModel model)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        if (ModelState.IsValid)
        {
            var systemcode = new SystemCode
            {
                Code = model.Code,
                Description = model.Description,
                IsActive = true,
                CreatedOn = DateTime.UtcNow,
                CreatedById = currentUserId,
                ModifiedOn = DateTime.UtcNow,
                ModifiedById = currentUserId
            };

            _context.Add(systemcode);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    // GET: SYSTEMCODES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var systemcode = await _context.SystemCodes.FindAsync(id);
        if (systemcode == null)
        {
            return NotFound();
        }
        return View(new SystemCodeFormViewModel
        {
            Id = systemcode.Id,
            Code = systemcode.Code,
            Description = systemcode.Description
        });
    }

    // POST: SYSTEMCODES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, SystemCodeFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var systemcode = await _context.SystemCodes.FindAsync(id);
        if (systemcode == null)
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
                systemcode.Code = model.Code;
                systemcode.Description = model.Description;
                systemcode.ModifiedOn = DateTime.UtcNow;
                systemcode.ModifiedById = currentUserId;

                _context.Update(systemcode);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SystemCodeExists(systemcode.Id))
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

    // GET: SYSTEMCODES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var systemcode = await _context.SystemCodes.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (systemcode == null)
        {
            return NotFound();
        }

        return View(new SystemCodeReadViewModel
        {
            Id = systemcode.Id,
            Code = systemcode.Code,
            Description = systemcode.Description,
            IsActive = systemcode.IsActive,
            CreatedOn = systemcode.CreatedOn
        });
    }

    // POST: SYSTEMCODES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var systemcode = await _context.SystemCodes.FindAsync(id);
        if (systemcode != null)
        {
            _context.SystemCodes.Remove(systemcode);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SystemCodeExists(int? id)
    {
        return _context.SystemCodes.Any(e => e.Id == id);
    }
}
