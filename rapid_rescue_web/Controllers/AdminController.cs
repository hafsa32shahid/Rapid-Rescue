using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using rapid_rescue_web.Models;
using rapid_rescue_web.ViewModels;
using RapidRescue.Data;
using System.Security.Claims;

namespace rapid_rescue_web.Controllers
{
    public class AdminController : Controller
    {

        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }


        public IActionResult Dashboard()
        {
            return View();
        }



        [HttpGet]
        public IActionResult List_Users()
        {
            var users = (from u in _context.Users
                         join r in _context.Roles on u.RoleId equals r.Role_Id
                         where r.RoleName != "Driver"
                         select new UserListViewModel
                         {
                             UserId = u.UserId,
                             FullName = u.FirstName + " " + u.LastName,
                             Email = u.Email,
                             Role = r.RoleName
                         })
                         .ToList();

            return View(users);
        }

        [HttpGet]
        public IActionResult EditUser(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new EditAdminrUser
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                RoleId = user.RoleId
            };

            var roles = _context.Roles
                .Where(r => r.Role_Id != 1) // exclude super admin if needed
                .ToList();

            ViewBag.Roles = new SelectList(roles, "Role_Id", "RoleName", model.RoleId);

            return View(model);
        }

        [HttpPost]
        public IActionResult EditUser(EditAdminrUser model)
        {
            var roles = _context.Roles
                .Where(r => r.Role_Id != 1)
                .ToList();

            ViewBag.Roles = new SelectList(roles, "Role_Id", "RoleName", model.RoleId);

            if (ModelState.IsValid)
            {
                var user = _context.Users.FirstOrDefault(u => u.UserId == model.UserId);
                if (user == null)
                {
                    return NotFound();
                }

                // Map ViewModel → Entity
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;
                user.RoleId = model.RoleId;
                user.UpdatedAt = DateTime.UtcNow;

                _context.SaveChanges();
                return RedirectToAction("List_Users", "Admin");
            }

            return View(model);
        }


        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                // Delete related PatientInfo
                var patientInfo = _context.PatientInfos.FirstOrDefault(p => p.UserId == id);
                if (patientInfo != null)
                {
                    _context.PatientInfos.Remove(patientInfo);
                }

                // Delete related Driver
                var driverInfo = _context.Drivers.FirstOrDefault(d => d.UserId == id);
                if (driverInfo != null)
                {
                    _context.Drivers.Remove(driverInfo);
                }

                // Finally, delete the user
                _context.Users.Remove(user);

                _context.SaveChanges();
            }

            return RedirectToAction("List_Users");
        }

        [HttpGet]
        public async Task<IActionResult> PendingRequest()
        {
            var requests = await _context.AmbulancesRequests
                .Where(r => r.Status == "Pending")
                .ToListAsync();

            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> MyAssignedRequests()
        {
            // Get the logged-in user's ID from session as string first
            var userIdStr = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userIdStr))
            {
                // Not logged in, redirect or return error
                return RedirectToAction("Login", "Account");
            }

            // Convert to int safely
            var userId = Convert.ToInt32(userIdStr);

            // Get driverId from logged-in user
            var driverId = await _context.Drivers
                .Where(d => d.UserId == userId)
                .Select(d => d.Id)
                .FirstOrDefaultAsync();

            var requests = await _context.AmbulancesRequests
                .Where(r => r.AssignedDriverId == driverId && r.Status != "Completed")
                .ToListAsync();

            return View(requests);
        }



        // API to get current location for a request
        [HttpGet]
        public async Task<IActionResult> GetLocation(int requestId)
        {
            var request = await _context.AmbulancesRequests
                .Where(r => r.RequestId == requestId)
                .Select(r => new
                {
                    latitude = r.CurrentLatitude,
                    longitude = r.CurrentLongitude
                })
                .FirstOrDefaultAsync();

            if (request == null)
                return NotFound();

            return Json(request);
        }

        // Mark request as completed
        [HttpPost]
        public async Task<IActionResult> CompleteRequest(int requestId)
        {
            var request = await _context.AmbulancesRequests.FindAsync(requestId);
            if (request == null) return NotFound();

            request.Status = "Completed";

            var ambulance = await _context.Ambulances.FindAsync(request.AssignedAmbulanceId);
            var driver = await _context.Drivers.FindAsync(request.AssignedDriverId);

            if (ambulance != null) ambulance.Status = "Available";
            if (driver != null) driver.Status = "Available";

            await _context.SaveChangesAsync();
            return Ok(new { success = true });
        }



        [HttpPost]
        public async Task<IActionResult> AssignAmbulanceDriver(int requestId, int ambulanceId, int driverId)
        {
            var request = await _context.AmbulancesRequests.FindAsync(requestId);
            if (request == null) return NotFound();

            // Assign ambulance and driver
            request.AssignedAmbulanceId = ambulanceId;
            request.AssignedDriverId = driverId;
            request.Status = "Assigned";

            // Mark ambulance and driver as unavailable
            var ambulance = await _context.Ambulances.FindAsync(ambulanceId);
            var driver = await _context.Drivers.FindAsync(driverId);

            if (ambulance != null) ambulance.Status = "InService";
            if (driver != null) driver.Status = "Maintenance"; 

            await _context.SaveChangesAsync();

            TempData["Success"] = "Ambulance and driver assigned successfully!";
            return RedirectToAction("PendingRequest","Admin"); // or your list view
        }


        [HttpPost]
        public async Task<IActionResult> UpdateLocation(int requestId, double latitude, double longitude)
        {
            var request = await _context.AmbulancesRequests.FindAsync(requestId);
            if (request == null) return NotFound();

            request.CurrentLatitude = latitude;
            request.CurrentLongitude = longitude;

            // Optionally update status to EnRoute
            if (request.Status == "Assigned")
                request.Status = "EnRoute";

            await _context.SaveChangesAsync();
            return Ok(new { success = true });
        }

    }
}
