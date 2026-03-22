using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assignment01.Data;
using Assignment01.Models;

namespace Assignment01.Controllers
{
    public class AttendeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AttendeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Attendees?eventId=1
        public async Task<IActionResult> Index(int eventId)
        {
            var attendees = await _context.Attendees
                .Where(a => a.EventId == eventId)
                .ToListAsync();

            ViewBag.EventId = eventId;

            var selectedEvent = await _context.Events.FindAsync(eventId);
            ViewBag.EventTitle = selectedEvent?.Title;

            return View(attendees);
        }

        // GET: /Attendees/Create?eventId=1
        public IActionResult Create(int eventId)
        {
            var attendee = new Attendee
            {
                EventId = eventId
            };

            ViewBag.EventId = eventId;
            return View(attendee);
        }

        // POST: /Attendees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Attendee attendee)
        {
            if (ModelState.IsValid)
            {
                attendee.Id = Guid.NewGuid().ToString();
                _context.Attendees.Add(attendee);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { eventId = attendee.EventId });
            }

            ViewBag.EventId = attendee.EventId;
            return View(attendee);
        }

        // GET: /Attendees/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attendee = await _context.Attendees.FindAsync(id);
            if (attendee == null)
            {
                return NotFound();
            }

            ViewBag.EventId = attendee.EventId;
            return View(attendee);
        }

        // POST: /Attendees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Attendee attendee)
        {
            if (id != attendee.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(attendee);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { eventId = attendee.EventId });
            }

            ViewBag.EventId = attendee.EventId;
            return View(attendee);
        }

        // GET: /Attendees/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attendee = await _context.Attendees.FirstOrDefaultAsync(a => a.Id == id);
            if (attendee == null)
            {
                return NotFound();
            }

            return View(attendee);
        }

        // POST: /Attendees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var attendee = await _context.Attendees.FindAsync(id);

            if (attendee != null)
            {
                int eventId = attendee.EventId;
                _context.Attendees.Remove(attendee);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { eventId });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}