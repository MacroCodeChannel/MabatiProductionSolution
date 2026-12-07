using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MabatiProductionSolution.Areas.Admin.ViewModels;
using MabatiProductionSolution.Data;

namespace MabatiProductionSolution.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class RolesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public RolesController(
        ApplicationDbContext context,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var roles = await _roleManager.Roles
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .ToListAsync();

        var userRoleLinks = await _context.Set<IdentityUserRole<string>>()
            .AsNoTracking()
            .ToListAsync();

        var items = roles
            .Select(r => new RoleListItemViewModel
            {
                Id = r.Id,
                Name = r.Name ?? string.Empty,
                NormalizedName = r.NormalizedName ?? string.Empty,
                UserCount = userRoleLinks.Count(x => x.RoleId == r.Id)
            })
            .ToList();

        return View(new RoleIndexViewModel { Items = items });
    }

    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        var users = await _userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);

        var vm = new RoleDetailsViewModel
        {
            Id = role.Id,
            Name = role.Name ?? string.Empty,
            NormalizedName = role.NormalizedName ?? string.Empty,
            Users = users
                .OrderBy(u => u.Email)
                .Select(u => string.IsNullOrWhiteSpace(u.FullName) ? (u.Email ?? u.UserName ?? u.Id) : $"{u.FullName} ({u.Email})")
                .ToList()
        };

        return View(vm);
    }

    public IActionResult Create()
    {
        return View(new RoleFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RoleFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var roleName = model.Name.Trim();
            if (await _roleManager.RoleExistsAsync(roleName))
            {
                ModelState.AddModelError(nameof(model.Name), "Role already exists.");
                return View(model);
            }

            var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }

            AddIdentityErrors(result);
        }

        return View(model);
    }

    public async Task<IActionResult> Edit(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        return View(new RoleFormViewModel
        {
            Id = role.Id,
            Name = role.Name ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, RoleFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var newName = model.Name.Trim();

            var duplicate = await _roleManager.Roles
                .AsNoTracking()
                .AnyAsync(r => r.Id != role.Id && r.Name == newName);

            if (duplicate)
            {
                ModelState.AddModelError(nameof(model.Name), "Another role with this name already exists.");
                return View(model);
            }

            role.Name = newName;
            role.NormalizedName = newName.ToUpperInvariant();

            var result = await _roleManager.UpdateAsync(role);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }

            AddIdentityErrors(result);
        }

        return View(model);
    }

    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        var users = await _userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);

        return View(new RoleDeleteViewModel
        {
            Id = role.Id,
            Name = role.Name ?? string.Empty,
            UserCount = users.Count,
            Users = users
                .OrderBy(u => u.Email)
                .Select(u => string.IsNullOrWhiteSpace(u.FullName) ? (u.Email ?? u.UserName ?? u.Id) : $"{u.FullName} ({u.Email})")
                .ToList()
        });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        var users = await _userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
        if (users.Count > 0)
        {
            ModelState.AddModelError(string.Empty, "Cannot delete a role that is assigned to users.");
            return View(new RoleDeleteViewModel
            {
                Id = role.Id,
                Name = role.Name ?? string.Empty,
                UserCount = users.Count,
                Users = users
                    .OrderBy(u => u.Email)
                    .Select(u => string.IsNullOrWhiteSpace(u.FullName) ? (u.Email ?? u.UserName ?? u.Id) : $"{u.FullName} ({u.Email})")
                    .ToList()
            });
        }

        var result = await _roleManager.DeleteAsync(role);
        if (!result.Succeeded)
        {
            AddIdentityErrors(result);
            return View(new RoleDeleteViewModel
            {
                Id = role.Id,
                Name = role.Name ?? string.Empty,
                UserCount = 0
            });
        }

        return RedirectToAction(nameof(Index));
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
