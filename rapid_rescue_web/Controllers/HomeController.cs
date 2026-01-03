using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RapidRescue.Data;
using Rescue.Models;

namespace rapid_rescue_web.Controllers
{

    public class HomeController : Controller
    {
        
     private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }
        [HttpGet]
        public IActionResult About()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Blogs()
        {
            return View();
        }

        [HttpGet]
        public IActionResult BlogsDetail()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpGet]
        public IActionResult HealthCare()
        {
            return View();
        }

        [HttpGet]
        public IActionResult HeartAttack()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult OurTeam()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Services()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Testimonials()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Gallery()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Feedback()
        {
            // Return empty form
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Feedback(FeedbackView vm)
        {
            if (ModelState.IsValid)
            {
                var feedback = new Feedback
                {
                    UserName = vm.UserName,
                    Message = vm.Message,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Feedbacks.Add(feedback);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Feedback submitted successfully!";
                return RedirectToAction("Index");
            }

            return View(vm);
        }



        public IActionResult DriverList()
        {
            var drivers = new List<DriverInfo>
            {
                // USA
                new DriverInfo { Name = "John Smith", Location = "New York, USA", Contact = "+1-202-555-0101" },
                new DriverInfo { Name = "Michael Johnson", Location = "Los Angeles, USA", Contact = "+1-202-555-0102" },
                new DriverInfo { Name = "David Williams", Location = "Chicago, USA", Contact = "+1-202-555-0103" },
                new DriverInfo { Name = "James Brown", Location = "Houston, USA", Contact = "+1-202-555-0104" },
                new DriverInfo { Name = "Robert Jones", Location = "Phoenix, USA", Contact = "+1-202-555-0105" },

                // UK
                new DriverInfo { Name = "William Taylor", Location = "London, UK", Contact = "+44-20-7946-0951" },
                new DriverInfo { Name = "Thomas Wilson", Location = "Manchester, UK", Contact = "+44-20-7946-0952" },
                new DriverInfo { Name = "Richard Moore", Location = "Birmingham, UK", Contact = "+44-20-7946-0953" },
                new DriverInfo { Name = "Joseph White", Location = "Leeds, UK", Contact = "+44-20-7946-0954" },
                new DriverInfo { Name = "Charles Harris", Location = "Glasgow, UK", Contact = "+44-20-7946-0955" },

                // Canada
                new DriverInfo { Name = "Daniel Martin", Location = "Toronto, Canada", Contact = "+1-416-555-1101" },
                new DriverInfo { Name = "Matthew Thompson", Location = "Vancouver, Canada", Contact = "+1-416-555-1102" },
                new DriverInfo { Name = "Anthony Garcia", Location = "Montreal, Canada", Contact = "+1-416-555-1103" },
                new DriverInfo { Name = "Christopher Martinez", Location = "Calgary, Canada", Contact = "+1-416-555-1104" },
                new DriverInfo { Name = "Andrew Robinson", Location = "Ottawa, Canada", Contact = "+1-416-555-1105" },

                // Australia
                new DriverInfo { Name = "Joshua Clark", Location = "Sydney, Australia", Contact = "+61-2-5550-2201" },
                new DriverInfo { Name = "Ethan Rodriguez", Location = "Melbourne, Australia", Contact = "+61-2-5550-2202" },
                new DriverInfo { Name = "Alexander Lewis", Location = "Brisbane, Australia", Contact = "+61-2-5550-2203" },
                new DriverInfo { Name = "Ryan Walker", Location = "Perth, Australia", Contact = "+61-2-5550-2204" },
                new DriverInfo { Name = "Nathan Hall", Location = "Adelaide, Australia", Contact = "+61-2-5550-2205" },

                // Germany
                new DriverInfo { Name = "Maximilian Schmidt", Location = "Berlin, Germany", Contact = "+49-30-5550-3301" },
                new DriverInfo { Name = "Felix Müller", Location = "Munich, Germany", Contact = "+49-30-5550-3302" },
                new DriverInfo { Name = "Lukas Schneider", Location = "Hamburg, Germany", Contact = "+49-30-5550-3303" },
                new DriverInfo { Name = "Jonas Weber", Location = "Cologne, Germany", Contact = "+49-30-5550-3304" },
                new DriverInfo { Name = "Leon Fischer", Location = "Frankfurt, Germany", Contact = "+49-30-5550-3305" },

                // France
                new DriverInfo { Name = "Lucas Bernard", Location = "Paris, France", Contact = "+33-1-5550-4401" },
                new DriverInfo { Name = "Hugo Dubois", Location = "Marseille, France", Contact = "+33-1-5550-4402" },
                new DriverInfo { Name = "Louis Thomas", Location = "Lyon, France", Contact = "+33-1-5550-4403" },
                new DriverInfo { Name = "Gabriel Robert", Location = "Toulouse, France", Contact = "+33-1-5550-4404" },
                new DriverInfo { Name = "Arthur Richard", Location = "Nice, France", Contact = "+33-1-5550-4405" },

                // More USA
                new DriverInfo { Name = "Logan Allen", Location = "San Diego, USA", Contact = "+1-202-555-0110" },
                new DriverInfo { Name = "Elijah Young", Location = "Dallas, USA", Contact = "+1-202-555-0111" },
                new DriverInfo { Name = "Mason King", Location = "San Jose, USA", Contact = "+1-202-555-0112" },
                new DriverInfo { Name = "Jacob Scott", Location = "Austin, USA", Contact = "+1-202-555-0113" },
                new DriverInfo { Name = "Benjamin Green", Location = "Jacksonville, USA", Contact = "+1-202-555-0114" },

                // More UK
                new DriverInfo { Name = "Oliver Adams", Location = "Liverpool, UK", Contact = "+44-20-7946-0960" },
                new DriverInfo { Name = "George Baker", Location = "Sheffield, UK", Contact = "+44-20-7946-0961" },
                new DriverInfo { Name = "Harry Turner", Location = "Bristol, UK", Contact = "+44-20-7946-0962" },
                new DriverInfo { Name = "Jack Carter", Location = "Newcastle, UK", Contact = "+44-20-7946-0963" },
                new DriverInfo { Name = "Noah Evans", Location = "Leicester, UK", Contact = "+44-20-7946-0964" },

                // More Canada
                new DriverInfo { Name = "Samuel Phillips", Location = "Edmonton, Canada", Contact = "+1-416-555-1110" },
                new DriverInfo { Name = "Owen Campbell", Location = "Winnipeg, Canada", Contact = "+1-416-555-1111" },
                new DriverInfo { Name = "Jack Parker", Location = "Quebec City, Canada", Contact = "+1-416-555-1112" },
                new DriverInfo { Name = "Henry Stewart", Location = "Hamilton, Canada", Contact = "+1-416-555-1113" },
                new DriverInfo { Name = "Thomas Morris", Location = "London, Canada", Contact = "+1-416-555-1114" },

                // More Australia
                new DriverInfo { Name = "Isaac Cooper", Location = "Hobart, Australia", Contact = "+61-2-5550-2210" },
                new DriverInfo { Name = "Lucas Bailey", Location = "Darwin, Australia", Contact = "+61-2-5550-2211" },
                new DriverInfo { Name = "Harrison Reed", Location = "Canberra, Australia", Contact = "+61-2-5550-2212" },
                new DriverInfo { Name = "Sebastian Ward", Location = "Gold Coast, Australia", Contact = "+61-2-5550-2213" },
                new DriverInfo { Name = "Xavier Hughes", Location = "Newcastle, Australia", Contact = "+61-2-5550-2214" },

                // More Germany
                new DriverInfo { Name = "Niklas Hoffmann", Location = "Stuttgart, Germany", Contact = "+49-30-5550-3310" },
                new DriverInfo { Name = "Tim Braun", Location = "Düsseldorf, Germany", Contact = "+49-30-5550-3311" },
                new DriverInfo { Name = "Fabian Herrmann", Location = "Dortmund, Germany", Contact = "+49-30-5550-3312" },
                new DriverInfo { Name = "Julian Vogel", Location = "Essen, Germany", Contact = "+49-30-5550-3313" },
                new DriverInfo { Name = "Simon Keller", Location = "Leipzig, Germany", Contact = "+49-30-5550-3314" }
            };

            return View(drivers);
        }
    }
}
