using System.Security.Claims;
using Assignment01.Data;
using Assignment01.Hubs;
using Assignment01.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Assignment01.Controllers
{
    public class EventManagerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<EventHub> _hubContext;

        public EventManagerController(AppDbContext context, IHubContext<EventHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .Include(e => e.Attendees)
                .Include(e => e.Organizer)
                .OrderBy(e => e.Date)
                .ToListAsync();

            return View(events);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ev = await _context.Events
                .Include(e => e.Attendees)
                .Include(e => e.Organizer)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null)
            {
                return NotFound();
            }

            return View(ev);
        }

        [Authorize(Roles = "Organizer")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Create([Bind("Title,Description,Date,Location,BannerImageUrl")] Event ev)
        {
            if (!ModelState.IsValid)
            {
                return View(ev);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            ev.OrganizerUserId = userId;

            _context.Events.Add(ev);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ev.OrganizerUserId != userId)
            {
                return Forbid();
            }

            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Date,Location,BannerImageUrl,OrganizerUserId")] Event ev)
        {
            if (id != ev.Id)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ev.OrganizerUserId != userId)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(ev);
            }

            try
            {
                _context.Update(ev);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Events.Any(e => e.Id == ev.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ev = await _context.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (ev == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ev.OrganizerUserId != userId)
            {
                return Forbid();
            }

            return View(ev);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ev.OrganizerUserId != userId)
            {
                return Forbid();
            }

            _context.Attendees.RemoveRange(ev.Attendees);
            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Register(int eventId)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .Include(e => e.Organizer)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (ev == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? "unknown@email.com";
            var name = User.Identity?.Name ?? "Registered User";

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var alreadyRegistered = await _context.Attendees
                .AnyAsync(a => a.EventId == eventId && a.UserId == userId);

            if (alreadyRegistered)
            {
                TempData["Error"] = "You are already registered for this event.";
                return RedirectToAction(nameof(Details), new { id = eventId });
            }

            var attendee = new Attendee
            {
                EventId = eventId,
                Name = name,
                Email = email,
                UserId = userId
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            var updatedAttendees = await _context.Attendees
                .Where(a => a.EventId == eventId)
                .OrderBy(a => a.Name)
                .Select(a => new
                {
                    name = a.Name,
                    email = a.Email
                })
                .ToListAsync();

            await _hubContext.Clients.Group($"event-{eventId}")
                .SendAsync("ReceiveAttendeeUpdate", updatedAttendees.Count, attendee.Name, updatedAttendees);

            if (!string.IsNullOrEmpty(ev.OrganizerUserId))
            {
                await _hubContext.Clients.User(ev.OrganizerUserId)
                    .SendAsync("ReceiveOrganizerNotification",
                        $"{attendee.Email} just registered for your {ev.Title}.");
            }

            TempData["Success"] = "Registration successful.";
            return RedirectToAction(nameof(Details), new { id = eventId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Unregister(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.EventId == eventId && a.UserId == userId);

            if (attendee == null)
            {
                TempData["Error"] = "You are not registered for this event.";
                return RedirectToAction(nameof(Details), new { id = eventId });
            }

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();

            var updatedAttendees = await _context.Attendees
                .Where(a => a.EventId == eventId)
                .OrderBy(a => a.Name)
                .Select(a => new
                {
                    name = a.Name,
                    email = a.Email
                })
                .ToListAsync();

            await _hubContext.Clients.Group($"event-{eventId}")
                .SendAsync("ReceiveAttendeeUpdate", updatedAttendees.Count, attendee.Name, updatedAttendees);

            TempData["Success"] = "You have unregistered from the event.";
            return RedirectToAction(nameof(Details), new { id = eventId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> AddAttendeeByOrganizer(int eventId, string name, string email)
        {
            var ev = await _context.Events.FirstOrDefaultAsync(e => e.Id == eventId);
            if (ev == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ev.OrganizerUserId != userId)
            {
                return Forbid();
            }

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            {
                TempData["Error"] = "Name and email are required.";
                return RedirectToAction(nameof(Details), new { id = eventId });
            }

            var attendee = new Attendee
            {
                EventId = eventId,
                Name = name,
                Email = email,
                UserId = null
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Attendee added successfully.";
            return RedirectToAction(nameof(Details), new { id = eventId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> RemoveAttendeeByOrganizer(int attendeeId)
        {
            var attendee = await _context.Attendees
                .Include(a => a.Event)
                .FirstOrDefaultAsync(a => a.Id == attendeeId);

            if (attendee == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (attendee.Event == null || attendee.Event.OrganizerUserId != userId)
            {
                return Forbid();
            }

            int eventId = attendee.EventId;

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Attendee removed successfully.";
            return RedirectToAction(nameof(Details), new { id = eventId });
        }
    }
}