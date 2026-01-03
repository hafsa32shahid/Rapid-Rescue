using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rapid_rescue_web.Models;
using RapidRescue.Data;

namespace rapid_rescue_web.Controllers
{
    public class AmbulanceRequestController : Controller
    {

        private readonly ApplicationDbContext _context;

        public AmbulanceRequestController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> RequestAmbulance()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RequestAmbulance(AmbulanceRequestViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userIdString = HttpContext.Session.GetString("UserId");
            int userId = int.TryParse(userIdString, out int uid) ? uid : 0;

            var request = new AmbulanceRequest
            {
                HospitalName = model.HospitalName,
                HospitalAddress = model.HospitalAddress,
                CustomerMobile = model.CustomerMobile,
                PickupAddress = model.PickupAddress,
                RequestType = model.RequestType,
                UserId = userId,
                RequestDate = DateTime.UtcNow
            };

            _context.AmbulancesRequests.Add(request);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Your ambulance request has been submitted!";
            return RedirectToAction("User_Profile", "User");
        }


        [HttpGet]
        public async Task<IActionResult> MyRequest()
        {
            // Get the logged-in user's ID from session
            int userId = Convert.ToInt32(HttpContext.Session.GetString("UserId"));

            var requests = await _context.AmbulancesRequests
                .Where(r => r.UserId == userId)
                .ToListAsync();

            return View(requests);
        }


    }
}

