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
    public class SaleAgentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SaleAgentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SaleAgents
        public async Task<IActionResult> Index()
        {
            var items = await _context.SaleAgents
                .AsNoTracking()
                .Include(s => s.Gender)
                .Select(s => new SaleAgentReadViewModel
                {
                    Id = s.Id,
                    AgentCode = s.AgentCode,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    FullName = s.FullName,
                    PhoneNumber = s.PhoneNumber,
                    EmailAddress = s.EmailAddress,
                    Address = s.Address,
                    PINNumber = s.PINNumber,
                    NationalIdNumber = s.NationalIdNumber,
                    GenderId = s.GenderId,
                    GenderDescription = s.Gender.Description,
                    IsActive = s.IsActive,
                    CreatedOn = s.CreatedOn
                })
                .ToListAsync();

            return View(items);
        }

        // GET: SaleAgents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var saleAgent = await _context.SaleAgents
                .AsNoTracking()
                .Include(s => s.Gender)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (saleAgent == null)
            {
                return NotFound();
            }

            return View(new SaleAgentReadViewModel
            {
                Id = saleAgent.Id,
                AgentCode = saleAgent.AgentCode,
                FirstName = saleAgent.FirstName,
                LastName = saleAgent.LastName,
                FullName = saleAgent.FullName,
                PhoneNumber = saleAgent.PhoneNumber,
                EmailAddress = saleAgent.EmailAddress,
                Address = saleAgent.Address,
                PINNumber = saleAgent.PINNumber,
                NationalIdNumber = saleAgent.NationalIdNumber,
                GenderId = saleAgent.GenderId,
                GenderDescription = saleAgent.Gender.Description,
                IsActive = saleAgent.IsActive,
                CreatedOn = saleAgent.CreatedOn
            });
        }

        // GET: SaleAgents/Create
        public IActionResult Create()
        {
            ViewData["GenderId"] = new SelectList(_context.SystemCodeDetails.Include(x=>x.SystemCode).Where(x=>x.SystemCode.Code== "Gender").OrderBy(s => s.Description), "Id", "Description");
            return View(new SaleAgentFormViewModel());
        }

        // POST: SaleAgents/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleAgentFormViewModel model)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return Challenge();
            }


            var activestatus = await _context.SystemCodeDetails
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.SystemCode.Code == "AgentStatus" && s.Code == "ACTIVE" && s.IsActive);



            if (ModelState.IsValid)
            {
                var saleAgent = new SaleAgent
                {
                    AgentCode = model.AgentCode,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    PhoneNumber = model.PhoneNumber,
                    EmailAddress = model.EmailAddress,
                    Address = model.Address,
                    PINNumber = model.PINNumber,
                    NationalIdNumber = model.NationalIdNumber,
                    GenderId = model.GenderId,
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow,
                    CreatedById = currentUserId,
                    ModifiedOn = DateTime.UtcNow,
                    StatusId = activestatus.Id,
                    ModifiedById = currentUserId
                };

                _context.Add(saleAgent);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenderId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "Gender").OrderBy(s => s.Description), "Id", "Description", model.GenderId);
            return View(model);
        }

        // GET: SaleAgents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var saleAgent = await _context.SaleAgents.FindAsync(id);
            if (saleAgent == null)
            {
                return NotFound();
            }
            ViewData["GenderId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "Gender").OrderBy(s => s.Description), "Id", "Description", saleAgent.GenderId);
            return View(new SaleAgentFormViewModel
            {
                Id = saleAgent.Id,
                AgentCode = saleAgent.AgentCode,
                FirstName = saleAgent.FirstName,
                LastName = saleAgent.LastName,
                PhoneNumber = saleAgent.PhoneNumber,
                EmailAddress = saleAgent.EmailAddress,
                Address = saleAgent.Address,
                PINNumber = saleAgent.PINNumber,
                NationalIdNumber = saleAgent.NationalIdNumber,
                GenderId = saleAgent.GenderId
            });
        }

        // POST: SaleAgents/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SaleAgentFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var saleAgent = await _context.SaleAgents.FindAsync(id);
            if (saleAgent == null)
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
               .FirstOrDefaultAsync(s => s.SystemCode.Code == "AgentStatus" && s.Code == "ACTIVE" && s.IsActive);


            if (ModelState.IsValid)
            {
                try
                {
                    saleAgent.AgentCode = model.AgentCode;
                    saleAgent.FirstName = model.FirstName;
                    saleAgent.LastName = model.LastName;
                    saleAgent.PhoneNumber = model.PhoneNumber;
                    saleAgent.EmailAddress = model.EmailAddress;
                    saleAgent.Address = model.Address;
                    saleAgent.PINNumber = model.PINNumber;
                    saleAgent.NationalIdNumber = model.NationalIdNumber;
                    saleAgent.GenderId = model.GenderId;
                    saleAgent.ModifiedOn = DateTime.UtcNow;
                    saleAgent.ModifiedById = currentUserId;
                    saleAgent.StatusId = activestatus.Id;

                    _context.Update(saleAgent);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SaleAgentExists(saleAgent.Id))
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
            ViewData["GenderId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "Gender").OrderBy(s => s.Description), "Id", "Description", model.GenderId);
            return View(model);
        }

        // GET: SaleAgents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var saleAgent = await _context.SaleAgents
                .AsNoTracking()
                .Include(s => s.Gender)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (saleAgent == null)
            {
                return NotFound();
            }

            return View(new SaleAgentReadViewModel
            {
                Id = saleAgent.Id,
                AgentCode = saleAgent.AgentCode,
                FirstName = saleAgent.FirstName,
                LastName = saleAgent.LastName,
                FullName = saleAgent.FullName,
                PhoneNumber = saleAgent.PhoneNumber,
                EmailAddress = saleAgent.EmailAddress,
                Address = saleAgent.Address,
                PINNumber = saleAgent.PINNumber,
                NationalIdNumber = saleAgent.NationalIdNumber,
                GenderId = saleAgent.GenderId,
                GenderDescription = saleAgent.Gender.Description,
                IsActive = saleAgent.IsActive,
                CreatedOn = saleAgent.CreatedOn
            });
        }

        // POST: SaleAgents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var saleAgent = await _context.SaleAgents.FindAsync(id);
            if (saleAgent != null)
            {
                _context.SaleAgents.Remove(saleAgent);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SaleAgentExists(int id)
        {
            return _context.SaleAgents.Any(e => e.Id == id);
        }
    }
}
