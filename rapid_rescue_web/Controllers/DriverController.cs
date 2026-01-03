using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rapid_rescue_web.Models;
using rapid_rescue_web.Models.ViewModels; // for EditDriverModel
using RapidRescue.Data;

namespace rapid_rescue_web.Controllers
{
    public class DriverController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DriverController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Driver
        public async Task<IActionResult> Index()
        {
            var list = await _context.Drivers.ToListAsync();
            return View(list);
        }

        // GET: Driver/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Driver/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Driver driver, IFormFile? Photo)
        {
            if (!ModelState.IsValid)
                return View(driver);

            if (Photo != null && Photo.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "images", "drivers");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(Photo.FileName)}";
                var filePath = Path.Combine(uploads, fileName);

                await using var stream = new FileStream(filePath, FileMode.Create);
                await Photo.CopyToAsync(stream);

                driver.PhotoPath = $"/images/drivers/{fileName}";
            }

            _context.Drivers.Add(driver);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Driver/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var driver = await _context.Drivers.FindAsync(id);
            if (driver == null) return NotFound();

            var vm = new EditDriverModel
            {
                Id = driver.Id,
                FullName = driver.FullName,
                LicenseNumber = driver.LicenseNumber,
                ContactNumber = driver.ContactNumber,
                ExistingPhotoPath = driver.PhotoPath
            };

            return View(vm);
        }

        // POST: Driver/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(EditDriverModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dbDriver = await _context.Drivers.FindAsync(model.Id);
            if (dbDriver == null) return NotFound();

            dbDriver.FullName = model.FullName;
            dbDriver.LicenseNumber = model.LicenseNumber;
            dbDriver.ContactNumber = model.ContactNumber;

            if (model.Photo != null && model.Photo.Length > 0)
            {
                // Delete old file if exists
                if (!string.IsNullOrEmpty(dbDriver.PhotoPath))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, dbDriver.PhotoPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                // Save new file
                var uploads = Path.Combine(_env.WebRootPath, "images", "drivers");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.Photo.FileName)}";
                var filePath = Path.Combine(uploads, fileName);

                await using var stream = new FileStream(filePath, FileMode.Create);
                await model.Photo.CopyToAsync(stream);

                dbDriver.PhotoPath = $"/images/drivers/{fileName}";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Driver/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.Id == id);

            if (driver == null) return NotFound();

            return View(driver);
        }



        // GET: Driver/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var driver = await _context.Drivers.FirstOrDefaultAsync(d => d.Id == id);
            if (driver == null) return NotFound();

            return View(driver);
        }

        // POST: Driver/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var driver = await _context.Drivers.FindAsync(id);
            if (driver == null) return NotFound();

            // Delete photo file if exists
            if (!string.IsNullOrEmpty(driver.PhotoPath))
            {
                var old = Path.Combine(_env.WebRootPath, driver.PhotoPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(old))
                    System.IO.File.Delete(old);
            }

            _context.Drivers.Remove(driver);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


    }
}
