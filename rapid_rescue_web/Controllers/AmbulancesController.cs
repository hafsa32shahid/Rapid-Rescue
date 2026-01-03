using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Crudwork.Models;
using RapidRescue.Data;

namespace Crudwork.Controllers
{
    public class AmbulancesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AmbulancesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Ambulances
        public async Task<IActionResult> Index()
        {
            var list = await _context.Ambulances.ToListAsync();
            return View(list);
        }

        // GET: /Ambulances/Create
        public IActionResult Create() => View();

        // POST: /Ambulances/Create
        [HttpPost]
        public async Task<IActionResult> Create(Ambulance ambulance)
        {
            if (!ModelState.IsValid) return View(ambulance);

            if (ambulance.PhotoFile != null && ambulance.PhotoFile.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "images", "ambulances");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(ambulance.PhotoFile.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                await using var stream = new FileStream(filePath, FileMode.Create);
                await ambulance.PhotoFile.CopyToAsync(stream);
                ambulance.PhotoPath = $"/images/ambulances/{fileName}";
            }

            _context.Ambulances.Add(ambulance);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Ambulances/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var amb = await _context.Ambulances.FindAsync(id);
            if (amb == null) return NotFound();
            return View(amb);
        }

        // POST: /Ambulances/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Ambulance ambulance)
        {
            if (id != ambulance.Id) return BadRequest();
            if (!ModelState.IsValid) return View(ambulance);

            var dbAmb = await _context.Ambulances.FindAsync(id);
            if (dbAmb == null) return NotFound();

            dbAmb.AmbulanceNumber = ambulance.AmbulanceNumber;
            dbAmb.ModelName = ambulance.ModelName;
            dbAmb.Status = ambulance.Status;
            dbAmb.EquipmentLevel = ambulance.EquipmentLevel;
            dbAmb.CurrentStatusNote = ambulance.CurrentStatusNote;

            if (ambulance.PhotoFile != null && ambulance.PhotoFile.Length > 0)
            {
                // delete old
                if (!string.IsNullOrEmpty(dbAmb.PhotoPath))
                {
                    var old = Path.Combine(_env.WebRootPath, dbAmb.PhotoPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(old)) System.IO.File.Delete(old);
                }

                var uploads = Path.Combine(_env.WebRootPath, "images", "ambulances");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(ambulance.PhotoFile.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                await using var stream = new FileStream(filePath, FileMode.Create);
                await ambulance.PhotoFile.CopyToAsync(stream);
                dbAmb.PhotoPath = $"/images/ambulances/{fileName}";
            }

            _context.Ambulances.Update(dbAmb);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Ambulances/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var amb = await _context.Ambulances.FirstOrDefaultAsync(a => a.Id == id);
            if (amb == null) return NotFound();
            return View(amb);
        }

        // GET: /Ambulances/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var amb = await _context.Ambulances.FirstOrDefaultAsync(a => a.Id == id);
            if (amb == null) return NotFound();
            return View(amb);
        }

        // POST: /Ambulances/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var amb = await _context.Ambulances.FindAsync(id);
            if (amb != null)
            {
                if (!string.IsNullOrEmpty(amb.PhotoPath))
                {
                    var old = Path.Combine(_env.WebRootPath, amb.PhotoPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(old)) System.IO.File.Delete(old);
                }
                _context.Ambulances.Remove(amb);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
