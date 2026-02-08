using Microsoft.AspNetCore.Mvc;
using Assignment01.Models;

namespace Assignment01.Controllers
{
    public class EventManagerController : Controller
    {
        // Static list (acts like a database)
        private static List<Event> _events = new List<Event>
        {
            new Event { Id = 1, Title = "Career Fair", Date = new DateTime(2026, 2, 1), Location = "Gym" },
            new Event { Id = 2, Title = "Tech Talk", Date = new DateTime(2026, 2, 8), Location = "Auditorium" },
            new Event { Id = 3, Title = "Hack Night", Date = new DateTime(2026, 2, 15), Location = "Library" }
        };

        // Event Manager Page
        public IActionResult Index()
        {
            ViewData["Title"] = "Event Manager";
            return View(_events);
        }

        // GET: Manage Attendees
        [HttpGet]
        public IActionResult ManageAttendees(int id)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            if (ev == null)
                return NotFound();

            return View(ev);
        }

        // POST: Sign up attendee
        [HttpPost]
        public IActionResult ManageAttendees(int id, Attendee attendee)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            if (ev == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(attendee.Name) || string.IsNullOrWhiteSpace(attendee.Email))
            {
                ViewData["Error"] = "Please enter Name and Email.";
                return View(ev);
            }

            ev.Attendees.Add(new Attendee
            {
                Name = attendee.Name,
                Email = attendee.Email
            });

            TempData["Success"] = "Attendee registered!";
            return RedirectToAction("ManageAttendees", new { id = id });
        }
    }
}
