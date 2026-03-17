using EventEase.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Public landing page
        public async Task<IActionResult> Index()
        {
            var upcomingEvents = await _context.Events
                .Include(e => e.Venue)
                .Where(e => e.EventDate >= DateTime.Today)
                .OrderBy(e => e.EventDate)
                .Take(6)
                .ToListAsync();

            var venues = await _context.Venues.Take(3).ToListAsync();

            ViewBag.Events = upcomingEvents;
            ViewBag.Venues = venues;
            return View();
        }

        // Admin / Specialist dashboard (requires login)
        [Authorize(Roles = "Admin,BookingSpecialist")]
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalVenues = await _context.Venues.CountAsync();
            ViewBag.TotalEvents = await _context.Events.CountAsync();
            ViewBag.TotalBookings = await _context.Bookings.CountAsync();
            ViewBag.UpcomingEvents = await _context.Events
                .Where(e => e.EventDate >= DateTime.Today)
                .CountAsync();

            var recentBookings = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .OrderByDescending(b => b.BookingDate)
                .Take(5)
                .ToListAsync();

            ViewBag.RecentBookings = recentBookings;
            return View();
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}
