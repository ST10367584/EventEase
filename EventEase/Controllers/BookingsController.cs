using EventEase.Data;
using EventEase.Models;
using EventEase.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    [Authorize(Roles = "Admin,BookingSpecialist")]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, DateTime? fromDate)
        {
            var query = _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(b =>
                    (b.CustomerName != null && b.CustomerName.Contains(search)) ||
                    b.BookingReference.Contains(search) ||
                    (b.Event != null && b.Event.EventName.Contains(search)) ||
                    (b.Venue != null && b.Venue.VenueName.Contains(search)));

            if (fromDate.HasValue)
                query = query.Where(b => b.BookingDate >= fromDate.Value);

            ViewBag.Search = search;
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            return View(await query.OrderByDescending(b => b.BookingDate).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings
                .Include(b => b.Event).ThenInclude(e => e!.Venue)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        public async Task<IActionResult> Create()
        {
            var vm = new BookingViewModel
            {
                BookingDate = DateTime.Today,
                Events = await _context.Events.OrderBy(e => e.EventName).ToListAsync(),
                Venues = await _context.Venues.OrderBy(v => v.VenueName).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingViewModel vm)
        {
            // Remove nav prop errors
            ModelState.Remove("Events");
            ModelState.Remove("Venues");

            if (ModelState.IsValid)
            {
                // Double-booking check: same venue, overlapping date
                var conflict = await _context.Bookings
                    .AnyAsync(b => b.VenueId == vm.VenueId && b.BookingDate.Date == vm.BookingDate.Date);

                if (conflict)
                {
                    ModelState.AddModelError("", "This venue is already booked on the selected date. Please choose a different date or venue.");
                    vm.Events = await _context.Events.OrderBy(e => e.EventName).ToListAsync();
                    vm.Venues = await _context.Venues.OrderBy(v => v.VenueName).ToListAsync();
                    return View(vm);
                }

                var booking = new Booking
                {
                    EventId = vm.EventId,
                    VenueId = vm.VenueId,
                    BookingDate = vm.BookingDate,
                    CustomerName = vm.CustomerName,
                    CustomerEmail = vm.CustomerEmail,
                    CustomerPhone = vm.CustomerPhone,
                    Notes = vm.Notes,
                    BookingReference = GenerateReference()
                };

                _context.Add(booking);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Booking confirmed! Reference: {booking.BookingReference}";
                return RedirectToAction(nameof(Details), new { id = booking.BookingId });
            }

            vm.Events = await _context.Events.OrderBy(e => e.EventName).ToListAsync();
            vm.Venues = await _context.Venues.OrderBy(v => v.VenueName).ToListAsync();
            return View(vm);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            var vm = new BookingViewModel
            {
                BookingId = booking.BookingId,
                EventId = booking.EventId,
                VenueId = booking.VenueId,
                BookingDate = booking.BookingDate,
                CustomerName = booking.CustomerName,
                CustomerEmail = booking.CustomerEmail,
                CustomerPhone = booking.CustomerPhone,
                Notes = booking.Notes,
                Events = await _context.Events.OrderBy(e => e.EventName).ToListAsync(),
                Venues = await _context.Venues.OrderBy(v => v.VenueName).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookingViewModel vm)
        {
            ModelState.Remove("Events");
            ModelState.Remove("Venues");

            if (ModelState.IsValid)
            {
                // Double-booking check (exclude current booking)
                var conflict = await _context.Bookings
                    .AnyAsync(b => b.VenueId == vm.VenueId && b.BookingDate.Date == vm.BookingDate.Date && b.BookingId != id);

                if (conflict)
                {
                    ModelState.AddModelError("", "This venue is already booked on the selected date.");
                    vm.Events = await _context.Events.OrderBy(e => e.EventName).ToListAsync();
                    vm.Venues = await _context.Venues.OrderBy(v => v.VenueName).ToListAsync();
                    return View(vm);
                }

                var booking = await _context.Bookings.FindAsync(id);
                if (booking == null) return NotFound();

                booking.EventId = vm.EventId;
                booking.VenueId = vm.VenueId;
                booking.BookingDate = vm.BookingDate;
                booking.CustomerName = vm.CustomerName;
                booking.CustomerEmail = vm.CustomerEmail;
                booking.CustomerPhone = vm.CustomerPhone;
                booking.Notes = vm.Notes;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Booking updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            vm.Events = await _context.Events.OrderBy(e => e.EventName).ToListAsync();
            vm.Venues = await _context.Venues.OrderBy(v => v.VenueName).ToListAsync();
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Booking deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        private static string GenerateReference()
        {
            return "EE-" + DateTime.Now.ToString("yyyyMMdd") + "-" + Guid.NewGuid().ToString("N")[..6].ToUpper();
        }
    }
}
