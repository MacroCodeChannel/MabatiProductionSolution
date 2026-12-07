using MabatiProductionSolution.Areas.Admin.ViewModels;
using MabatiProductionSolution.Data;
using MabatiProductionSolution.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MabatiProductionSolution.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class UsersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(ApplicationDbContext context,UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.Users
            .AsNoTracking()
            .Include(u => u.Gender)
            .Include(u => u.UserType)
            .Include(u => u.SalesAgent)
            .OrderBy(u => u.Email)
            .ToListAsync();

        var items = new List<UserListItemViewModel>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            items.Add(new UserListItemViewModel
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                UserName = user.UserName ?? string.Empty,
                FullName = user.FullName ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                GenderDescription = user.Gender?.Description,
                UserTypeDescription = user.UserType?.Description,
                SalesAgentName = user.SalesAgent?.FullName,
                EmailConfirmed = user.EmailConfirmed,
                IsLockedOut = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow,
                LockoutEnd = user.LockoutEnd,
                Roles = roles.ToList()
            });
        }

        return View(new UserIndexViewModel { Items = items });
    }

    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var user = await _context.Users
            .AsNoTracking()
            .Include(u => u.Gender)
            .Include(u => u.UserType)
            .Include(u => u.SalesAgent)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(user);

        return View(new UserDetailsViewModel
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            UserName = user.UserName ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName ?? string.Empty,
            MiddleName = user.MiddleName,
            LastName = user.LastName ?? string.Empty,
            FullName = user.FullName ?? string.Empty,
            GenderDescription = user.Gender?.Description,
            UserTypeDescription = user.UserType?.Description,
            SalesAgentName = user.SalesAgent?.FullName,
            EmailConfirmed = user.EmailConfirmed,
            LockoutEnabled = user.LockoutEnabled,
            IsLockedOut = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow,
            LockoutEnd = user.LockoutEnd,
            Roles = roles.ToList()
        });
    }

    public async Task<IActionResult> Create()
    {
        var model = new UserFormViewModel();
        await PopulateLookupsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Password is required.");
        }

        if (ModelState.IsValid)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                MiddleName = model.MiddleName,
                LastName = model.LastName,
                GenderId = model.GenderId,
                UserTypeId = model.UserTypeId,
                SalesAgentId = model.SalesAgentId,
                EmailConfirmed = true,
                LockoutEnabled = true
            };

            var result = await _userManager.CreateAsync(user, model.Password!);
            if (result.Succeeded)
            {
                await SyncUserRolesAsync(user, model.SelectedRoles);
                return RedirectToAction(nameof(Index));
            }

            AddIdentityErrors(result);
        }

        await PopulateLookupsAsync(model);
        return View(model);
    }

    public async Task<IActionResult> Edit(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var user = await _userManager.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(user);

        var model = new UserFormViewModel
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName ?? string.Empty,
            MiddleName = user.MiddleName,
            LastName = user.LastName ?? string.Empty,
            GenderId = user.GenderId,
            UserTypeId = user.UserTypeId,
            SalesAgentId = user.SalesAgentId,
            SelectedRoles = roles.ToList()
        };

        await PopulateLookupsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UserFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            user.Email = model.Email;
            user.UserName = model.Email;
            user.FirstName = model.FirstName;
            user.MiddleName = model.MiddleName;
            user.LastName = model.LastName;
            user.GenderId = model.GenderId;
            user.UserTypeId = model.UserTypeId;
            user.SalesAgentId = model.SalesAgentId;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                await SyncUserRolesAsync(user, model.SelectedRoles);
                return RedirectToAction(nameof(Index));
            }

            AddIdentityErrors(result);
        }

        await PopulateLookupsAsync(model);
        return View(model);
    }

    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        return View(new UserDeleteViewModel
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName ?? string.Empty,
            IsLockedOut = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow
        });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            AddIdentityErrors(result);
            return View(new UserDeleteViewModel
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FullName = user.FullName ?? string.Empty,
                IsLockedOut = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow
            });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        user.LockoutEnabled = true;
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        await _userManager.SetLockoutEndDateAsync(user, null);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ResetPassword(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        return View(new UserPasswordAdminViewModel
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(UserPasswordAdminViewModel model)
    {
        var user = await _userManager.FindByIdAsync(model.Id);
        if (user == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var removeResult = await _userManager.RemovePasswordAsync(user);
            if (!removeResult.Succeeded)
            {
                AddIdentityErrors(removeResult);
                model.Email = user.Email ?? string.Empty;
                return View(model);
            }

            var addResult = await _userManager.AddPasswordAsync(user, model.NewPassword);
            if (addResult.Succeeded)
            {
                return RedirectToAction(nameof(Details), new { id = user.Id });
            }

            AddIdentityErrors(addResult);
        }

        model.Email = user.Email ?? string.Empty;
        return View(model);
    }

    public async Task<IActionResult> ChangePassword(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        return View(new UserPasswordAdminViewModel
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(UserPasswordAdminViewModel model)
    {
        var user = await _userManager.FindByIdAsync(model.Id);
        if (user == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, resetToken, model.NewPassword);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Details), new { id = user.Id });
            }

            AddIdentityErrors(result);
        }

        model.Email = user.Email ?? string.Empty;
        return View(model);
    }

    private async Task PopulateLookupsAsync(UserFormViewModel model)
    {
        var genders = await _context.SystemCodeDetails.Include(x => x.SystemCode)
            .AsNoTracking()
            .Where(s => s.IsActive && s.SystemCode.Code == "Gender")
            .OrderBy(s => s.Description)
            .ToListAsync();

        var userTypes = await _context.SystemCodeDetails.Include(x=>x.SystemCode)
            .AsNoTracking()
            .Where(s => s.IsActive && s.SystemCode.Code== "UserType")
            .OrderBy(s => s.Description)
            .ToListAsync();

        var agents = await _context.SaleAgents
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.FirstName)
            .ThenBy(s => s.LastName)
            .ToListAsync();

        var roles = await _roleManager.Roles
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .ToListAsync();

        model.GenderOptions = genders
            .Select(g => new SelectListItem(g.Description, g.Id.ToString(), model.GenderId == g.Id))
            .ToList();

        model.UserTypeOptions = userTypes
            .Select(u => new SelectListItem(u.Description, u.Id.ToString(), model.UserTypeId == u.Id))
            .ToList();

        model.SalesAgentOptions = agents
            .Select(a => new SelectListItem(a.FullName, a.Id.ToString(), model.SalesAgentId == a.Id))
            .ToList();

        model.RoleOptions = roles
            .Select(r => new SelectListItem(r.Name ?? string.Empty, r.Name ?? string.Empty, model.SelectedRoles.Contains(r.Name ?? string.Empty)))
            .ToList();
    }

    private async Task SyncUserRolesAsync(ApplicationUser user, IEnumerable<string> selectedRoles)
    {
        var selected = selectedRoles
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var role in selected)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        var toAdd = selected.Except(currentRoles, StringComparer.OrdinalIgnoreCase).ToList();
        var toRemove = currentRoles.Except(selected, StringComparer.OrdinalIgnoreCase).ToList();

        if (toAdd.Count != 0)
        {
            await _userManager.AddToRolesAsync(user, toAdd);
        }

        if (toRemove.Count != 0)
        {
            await _userManager.RemoveFromRolesAsync(user, toRemove);
        }
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
