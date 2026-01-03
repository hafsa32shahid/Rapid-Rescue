using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rapid_rescue_web.Models;
using rapid_rescue_web.Models.ViewModels;
using RapidRescue.Data;

namespace rapid_rescue_web.Controllers
{
    public class DriverProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DriverProfileController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private int? GetUserId()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (int.TryParse(userIdStr, out int userId))
                return userId;
            return null;
        }

        // ================= DRIVER ACTIONS =================

        [HttpGet]
        public async Task<IActionResult> Create(int? userId)
        {
            userId ??= GetUserId();
            if (userId == null)
                return RedirectToAction("Login_User", "User");

            var existingDriver = await _context.Drivers.FirstOrDefaultAsync(d => d.UserId == userId);
            if (existingDriver != null)
                return RedirectToAction("Details", new { id = existingDriver.Id });

            var model = new DriverViewModel { UserId = userId.Value };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DriverViewModel model)
        {
            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login_User", "User");

            if (!ModelState.IsValid) return View(model);

            // Check if driver already exists
            var existingDriver = await _context.Drivers.FirstOrDefaultAsync(d => d.UserId == userId);
            if (existingDriver != null) return RedirectToAction("Details", new { id = existingDriver.Id });

            var driver = new Driver
            {
                FullName = model.FullName,
                LicenseNumber = model.LicenseNumber,
                ContactNumber = model.ContactNumber,
                UserId = userId.Value // Only set UserId, EF will handle the User navigation
            };

            // Handle photo upload
            if (model.Photo != null && model.Photo.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "assets", "Drivers");
                Directory.CreateDirectory(uploads);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.Photo.FileName)}";
                var filePath = Path.Combine(uploads, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await model.Photo.CopyToAsync(stream);

                driver.PhotoPath = $"/assets/Drivers/{fileName}";
            }

            _context.Drivers.Add(driver);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Driver profile created successfully!";
            return RedirectToAction("Details", new { id = driver.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int UserId)
        {
            var driver = await _context.Drivers.FirstOrDefaultAsync(d => d.Id == UserId);
            if (driver == null) return NotFound();
            return View(driver);
        }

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

        [HttpPost]
        [ValidateAntiForgeryToken]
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
                // Delete old file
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

        [HttpGet]
        public async Task<IActionResult> MyRequest()
        {
            // Get the logged-in user's ID from session
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = int.Parse(userIdStr);

            // Get driverId from the Drivers table
            var driverId = await _context.Drivers
                .Where(d => d.UserId == userId)
                .Select(d => d.Id)
                .FirstOrDefaultAsync();

            if (driverId == 0)
            {
                return NotFound("Driver not found.");
            }

            // Fetch assigned requests
            var requests = await _context.AmbulancesRequests
                .Where(r => r.AssignedDriverId == driverId && r.Status != "Completed")
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(requests);
        }


    }
}