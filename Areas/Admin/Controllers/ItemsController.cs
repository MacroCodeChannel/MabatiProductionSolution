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
    public class ItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ItemsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Items
        public async Task<IActionResult> Index()
        {
            var items = await _context.Items
                .AsNoTracking()
                .Include(i => i.ItemType)
                .Include(i => i.Status)
                .Select(i => new ItemReadViewModel
                {
                    Id = i.Id,
                    Name = i.Name,
                    Description = i.Description,
                    ItemTypeId = i.ItemTypeId,
                    ItemTypeDescription = i.ItemType.Description,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    StatusId = i.StatusId,
                    StatusDescription = i.Status.Description,
                    Discount = i.Discount,
                    TotalPrice = i.TotalPrice,
                    KeyFeatures = i.KeyFeatures,
                    PhotoPath = i.PhotoPath,
                    CreatedOn = i.CreatedOn
                })
                .ToListAsync();

            return View(items);
        }

        // GET: Items/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.Items
                .AsNoTracking()
                .Include(i => i.ItemType)
                .Include(i => i.Status)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (item == null)
            {
                return NotFound();
            }

            return View(new ItemReadViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                ItemTypeId = item.ItemTypeId,
                ItemTypeDescription = item.ItemType.Description,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                StatusId = item.StatusId,
                StatusDescription = item.Status.Description,
                Discount = item.Discount,
                TotalPrice = item.TotalPrice,
                KeyFeatures = item.KeyFeatures,
                PhotoPath = item.PhotoPath,
                CreatedOn = item.CreatedOn
            });
        }

        // GET: Items/Create
        public IActionResult Create()
        {
            ViewData["ItemTypeId"] = new SelectList(_context.SystemCodeDetails.AsNoTracking().Include(x=>x.SystemCode).Where(x=>x.SystemCode.Code== "ProductCategories").OrderBy(s => s.Description), "Id", "Description");
            ViewData["StatusId"] = new SelectList(_context.SystemCodeDetails.AsNoTracking().Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "Status").OrderBy(s => s.Description), "Id", "Description");
            return View(new ItemFormViewModel());
        }

        // POST: Items/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ItemFormViewModel model)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return Challenge();
            }

            var status = await _context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "Status" && x.Code== "ACTIVE").FirstOrDefaultAsync();
            model.StatusId = status.Id;

            if (ModelState.IsValid)
            {
                var item = new Item
                {
                    Name = model.Name,
                    Description = model.Description,
                    ItemTypeId = model.ItemTypeId,
                    Quantity = model.Quantity,
                    UnitPrice = model.UnitPrice,
                    StatusId = model.StatusId,
                    Discount = model.Discount,
                    KeyFeatures = model.KeyFeatures,
                    PhotoPath = model.PhotoPath,
                    CreatedOn = DateTime.UtcNow,
                    CreatedById = currentUserId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedById = currentUserId
                };

                if (model.PhotoFile is not null)
                {
                    item.PhotoPath = await SavePhotoAsync(model.PhotoFile);
                }

                _context.Add(item);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ItemTypeId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "ProductCategories")  .OrderBy(s => s.Description), "Id", "Description", model.ItemTypeId);
           
            return View(model);
        }

        // GET: Items/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            ViewData["ItemTypeId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "ProductCategories").OrderBy(s => s.Description), "Id", "Description", item.ItemTypeId);
            return View(new ItemFormViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                ItemTypeId = item.ItemTypeId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                StatusId = item.StatusId,
                Discount = item.Discount,
                KeyFeatures = item.KeyFeatures,
                PhotoPath = item.PhotoPath
            });
        }

        // POST: Items/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ItemFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return Challenge();
            }


            var status = await _context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "Status" && x.Code == "ACTIVE").FirstOrDefaultAsync();
            model.StatusId = status.Id;

            if (ModelState.IsValid)
            {
                try
                {
                    item.Name = model.Name;
                    item.Description = model.Description;
                    item.ItemTypeId = model.ItemTypeId;
                    item.Quantity = model.Quantity;
                    item.UnitPrice = model.UnitPrice;
                    item.StatusId = model.StatusId;
                    item.Discount = model.Discount;
                    item.KeyFeatures = model.KeyFeatures;
                    item.PhotoPath = model.PhotoPath;

                    if (model.PhotoFile is not null)
                    {
                        if (!string.IsNullOrWhiteSpace(item.PhotoPath))
                        {
                            DeletePhotoIfExists(item.PhotoPath);
                        }

                        item.PhotoPath = await SavePhotoAsync(model.PhotoFile);
                    }
                    item.ModifiedOn = DateTime.UtcNow;
                    item.ModifiedById = currentUserId;

                    _context.Update(item);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ItemExists(item.Id))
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
            ViewData["ItemTypeId"] = new SelectList(_context.SystemCodeDetails.Include(x => x.SystemCode).Where(x => x.SystemCode.Code == "ProductCategories").OrderBy(s => s.Description), "Id", "Description", model.ItemTypeId);
            return View(model);
        }

        // GET: Items/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.Items
                .AsNoTracking()
                .Include(i => i.ItemType)
                .Include(i => i.Status)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (item == null)
            {
                return NotFound();
            }

            return View(new ItemReadViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                ItemTypeId = item.ItemTypeId,
                ItemTypeDescription = item.ItemType.Description,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                StatusId = item.StatusId,
                StatusDescription = item.Status.Description,
                Discount = item.Discount,
                TotalPrice = item.TotalPrice,
                KeyFeatures = item.KeyFeatures,
                PhotoPath = item.PhotoPath,
                CreatedOn = item.CreatedOn
            });
        }

        // POST: Items/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item != null)
            {
                _context.Items.Remove(item);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ItemExists(int id)
        {
            return _context.Items.Any(e => e.Id == id);
        }

        private async Task<string> SavePhotoAsync(IFormFile photoFile)
        {
            var uploadsRoot = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "items");
            Directory.CreateDirectory(uploadsRoot);

            var extension = Path.GetExtension(photoFile.FileName);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadsRoot, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await photoFile.CopyToAsync(stream);

            return $"/uploads/items/{fileName}";
        }

        private void DeletePhotoIfExists(string photoPath)
        {
            var relativePath = photoPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);

            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}
