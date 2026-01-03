using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using rapid_rescue_web.Models;
using rapid_rescue_web.ViewModels;
using RapidRescue.Data;
using System;

namespace rapid_rescue_web.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }


        private int? GetUserId()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (int.TryParse(userIdStr, out int userId))
                return userId;
            return null;
        }

        [HttpGet]
        public IActionResult Register_User()
        {
            // Fetch all roles except admin (assuming admin Role_Id = 1)
            var roles = _context.Roles
                                .Where(r => r.Role_Id != 1)
                                .ToList();

            ViewBag.Roles = new SelectList(roles, "Role_Id", "RoleName");

            return View();
        }

        [HttpPost]
        public IActionResult Register_User(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new Users
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    Password = model.Password, // hash in production
                    RoleId = model.RoleId
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                // Redirect to role-specific detail form
                switch (user.Role?.RoleName)
                {
                    case "User":
                        return RedirectToAction("PatientForm", "User", new { userId = user.UserId });
                    case "Driver":
                        return RedirectToAction("DriverForm", "DriverProfile", new { userId = user.UserId });
                    default:
                        // fallback: redirect to login
                        return RedirectToAction("Login_User", "User");
                }
            }

            // reload roles for validation errors
            var roles = _context.Roles
                .Where(r => r.Role_Id != 1)
                .ToList();
            ViewBag.Roles = new SelectList(roles, "Role_Id", "RoleName");

            return View(model);
        }


        [HttpGet]
        public IActionResult CreatePatientInfo()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login_User");

            // Check if patient info already exists
            var existing = _context.PatientInfos.FirstOrDefault(p => p.UserId == int.Parse(userId));
            if (existing != null)
                return RedirectToAction("User_Profile");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreatePatientInfo(PatientInfo model)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login_User");

            int userId = int.Parse(userIdStr);

            if (ModelState.IsValid)
            {
                var patient = new PatientInfo
                {
                    UserId = userId,
                    Address = model.Address,
                    Phone = model.Phone,
                    Age = model.Age,
                    MedicalCondition = model.MedicalCondition,
                    Allergies = model.Allergies,
                    CreatedAt = DateTime.Now
                };

                _context.PatientInfos.Add(patient);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Patient info added successfully!";
                return RedirectToAction("User_Profile", "User");
            }

            // If model validation fails, redisplay form with errors
            return View(model);
        }

        [HttpGet]
        public IActionResult Login_User()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login_User(string email, string password)
        {
            // Include Role so that Role navigation property is loaded
            var user = _context.Users
                .Include(u => u.Role)  // <-- important
                .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("UserId", user.UserId.ToString());
                HttpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserRole", user.Role?.RoleName ?? "User");

                TempData["SuccessMessage"] = "You have logged in successfully.";

                var roleName = user.Role?.RoleName?.Trim(); // safe trimming
                switch (roleName)
                {
                    case "User":
                        // Check if patient info exists
                        var patientExists = _context.PatientInfos.Any(p => p.UserId == user.UserId);
                        if (!patientExists)
                            return RedirectToAction("CreatePatientInfo", "User");
                        else
                            return RedirectToAction("User_Profile", "User");

                    case "Driver":
                        // Check if driver profile exists
                        var driverExists = _context.Drivers.Any(d => d.UserId == user.UserId);
                        if (!driverExists)
                            return RedirectToAction("Create", "DriverProfile", new { userId = user.UserId });
                        else
                            return RedirectToAction("Details", "DriverProfile", new { userId = user.UserId });

                    case "Admin":
                        // Redirect admins to dashboard
                        return RedirectToAction("Dashboard", "Admin");

                    default:
                        return RedirectToAction("Login_User", "User");
                }
            }

            TempData["ErrorMessage"] = "You are not registered. Please register first.";
            return View();
        }

        [HttpGet]
public IActionResult User_Profile()
{
    var userIdStr = HttpContext.Session.GetString("UserId");
    if (string.IsNullOrEmpty(userIdStr))
        return RedirectToAction("Login_User");

    int userId = int.Parse(userIdStr);

    // Get user info
    var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
    if (user == null)
        return RedirectToAction("Login_User");

    // Get patient info
    var patient = _context.PatientInfos.FirstOrDefault(p => p.UserId == userId);

    var model = new UserProfileViewModel
    {
        UserName = $"{user.FirstName} {user.LastName}",
        Email = user.Email,
        Role = HttpContext.Session.GetString("UserRole") ?? "User",
        PatientInfo = patient
    };

    return View(model);
}


        [HttpGet]
        public IActionResult EditProfile()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login_User", "User");
            }

            var user = _context.Users.FirstOrDefault(u => u.Email == userEmail);
            if (user == null) return NotFound();

            var model = new EditUserViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult EditProfile(EditUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userEmail = HttpContext.Session.GetString("UserEmail");
                var user = _context.Users.FirstOrDefault(u => u.Email == userEmail);

                if (user == null) return NotFound();

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;

                _context.SaveChanges();

                TempData["SuccessMessage"] = "Profile updated successfully!";
                return RedirectToAction("User_Profile", "User",user.UserId);
            }

            return View(model);
        }


        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return RedirectToAction("Login_User", "User");

            var user = _context.Users.FirstOrDefault(u => u.Email == userEmail);
            if (user == null)
                return RedirectToAction("Login_User", "User");

            // Check current password (plaintext version — should hash in real apps)
            if (user.Password != model.CurrentPassword)
            {
                ModelState.AddModelError("", "Current password is incorrect");
                return View(model);
            }

            // Update password
            user.Password = model.NewPassword;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Password changed successfully!";
            return RedirectToAction("User_Profile","User");
        }

        public IActionResult Logout()
        {
            // Clear all session data
            HttpContext.Session.Clear();

            // Redirect to home page
            return RedirectToAction("Index", "Home");
        }


        [HttpPost]
        public async Task<IActionResult> DeleteProfile()
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login_User");

            // Delete Driver info if exists
            var driver = await _context.Drivers.FirstOrDefaultAsync(d => d.UserId == userId);
            if (driver != null)
            {
                if (!string.IsNullOrEmpty(driver.PhotoPath))
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", driver.PhotoPath.TrimStart('/'));
                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                }
                _context.Drivers.Remove(driver);
            }

            // Delete Patient info if exists
            var patient = await _context.PatientInfos.FirstOrDefaultAsync(p => p.UserId == userId);
            if (patient != null)
            {
                _context.PatientInfos.Remove(patient);
            }

            // Delete the user itself
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user != null)
            {
                _context.Users.Remove(user);
            }

            await _context.SaveChangesAsync();

            // Clear session and logout
            HttpContext.Session.Clear();

            TempData["SuccessMessage"] = "Profile deleted successfully!";
            return RedirectToAction("Index", "Home");
        }


    }
}
