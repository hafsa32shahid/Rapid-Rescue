using Microsoft.AspNetCore.Mvc;
using RapidRescue.Data;
using RapidRescue.Models;

namespace RapidRescue.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Contact
        public IActionResult Contact_Add()
        {
            return View();
        }

        // POST: Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact_Add(Contact contact)
        {
            if (ModelState.IsValid)
            {
                _context.Contacts.Add(contact);
                _context.SaveChanges();

                // Store success message in TempData
                TempData["SuccessMessage"] = "Your form has been successfully submitted!";

                // Redirect to GET action
                return RedirectToAction("Index");
            }

            return View(contact);
        }

    }
}
