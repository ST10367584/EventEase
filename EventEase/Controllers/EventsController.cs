using EventEase.Data;
using EventEase.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Public: anyone can view events
        public async Task<IActionResult> Index(string? search, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.Events.Include(e => e.Venue).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.EventName.Contains(search) || (e.Description != null && e.Description.Contains(search)));

            if (fromDate.HasValue)
                query = query.Where(e => e.EventDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(e => e.EventDate <= toDate.Value);

            ViewBag.Search = search;
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
            return View(await query.OrderBy(e => e.EventDate).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var ev = await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.EventId == id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [Authorize(Roles = "Admin,BookingSpecialist")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Venues = new SelectList(await _context.Venues.OrderBy(v => v.VenueName).ToListAsync(), "VenueId", "VenueName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,BookingSpecialist")]
        public async Task<IActionResult> Create(Event ev)
        {
            if (ev.EndDate < ev.EventDate)
                ModelState.AddModelError("EndDate", "End date cannot be before start date.");

            if (ModelState.IsValid)
            {
                _context.Add(ev);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Event '{ev.EventName}' created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Venues = new SelectList(await _context.Venues.OrderBy(v => v.VenueName).ToListAsync(), "VenueId", "VenueName", ev.VenueId);
            return View(ev);
        }

        [Authorize(Roles = "Admin,BookingSpecialist")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();
            ViewBag.Venues = new SelectList(await _context.Venues.OrderBy(v => v.VenueName).ToListAsync(), "VenueId", "VenueName", ev.VenueId);
            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,BookingSpecialist")]
        public async Task<IActionResult> Edit(int id, Event ev)
        {
            if (id != ev.EventId) return NotFound();

            if (ev.EndDate < ev.EventDate)
                ModelState.AddModelError("EndDate", "End date cannot be before start date.");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ev);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Event '{ev.EventName}' updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Events.AnyAsync(e => e.EventId == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Venues = new SelectList(await _context.Venues.OrderBy(v => v.VenueName).ToListAsync(), "VenueId", "VenueName", ev.VenueId);
            return View(ev);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var ev = await _context.Events.Include(e => e.Venue).FirstOrDefaultAsync(e => e.EventId == id);
            if (ev == null) return NotFound();

            var hasBookings = await _context.Bookings.AnyAsync(b => b.EventId == id);
            ViewBag.HasBookings = hasBookings;
            return View(ev);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hasBookings = await _context.Bookings.AnyAsync(b => b.EventId == id);
            if (hasBookings)
            {
                TempData["Error"] = "Cannot delete this event — it has existing bookings.";
                return RedirectToAction(nameof(Index));
            }

            var ev = await _context.Events.FindAsync(id);
            if (ev != null)
            {
                _context.Events.Remove(ev);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Event deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
