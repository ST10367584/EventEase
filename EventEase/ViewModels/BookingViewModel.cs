using EventEase.Models;
using System.ComponentModel.DataAnnotations;

namespace EventEase.ViewModels
{
    public class BookingViewModel
    {
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Please select an event.")]
        [Display(Name = "Event")]
        public int EventId { get; set; }

        [Required(ErrorMessage = "Please select a venue.")]
        [Display(Name = "Venue")]
        public int VenueId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Booking Date")]
        public DateTime BookingDate { get; set; } = DateTime.Today;

        [Display(Name = "Customer Name")]
        [StringLength(150)]
        public string? CustomerName { get; set; }

        [Display(Name = "Customer Email")]
        [StringLength(200)]
        [EmailAddress]
        public string? CustomerEmail { get; set; }

        [Display(Name = "Customer Phone")]
        [StringLength(20)]
        public string? CustomerPhone { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public IEnumerable<Event>? Events { get; set; }
        public IEnumerable<Venue>? Venues { get; set; }
    }
}
