using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assignment01.Data;
using Assignment01.Models;

namespace Assignment01.Controllers
{
    public class AttendeesController : Controller
    {
        private readonly AppDbContext _context;

        public AttendeesController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Organizer")]
        public IActionResult Add(int eventId)
        {
            var attendee = new Attendee
            {
                EventId = eventId
            };

            return View("~/Views/Attendees/Add.cshtml", attendee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Add([Bind("Id,Name,Email,EventId")] Attendee attendee)
        {
            if (ModelState.IsValid)
            {
                _context.Attendees.Add(attendee);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "Events", new { id = attendee.EventId });
            }

            return View("~/Views/Attendees/Add.cshtml", attendee);
        }

        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Remove(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attendee = await _context.Attendees
                .Include(a => a.Event)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (attendee == null)
            {
                return NotFound();
            }

            return View("~/Views/Attendees/Remove.cshtml", attendee);
        }

        [HttpPost, ActionName("Remove")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> RemoveConfirmed(int id)
        {
            var attendee = await _context.Attendees.FindAsync(id);

            if (attendee == null)
            {
                return NotFound();
            }

            int eventId = attendee.EventId;

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Events", new { id = eventId });
        }
    }
}