using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        [Required]
        public int EventId { get; set; }

        [ForeignKey("EventId")]
        public Event? Event { get; set; }

        [Required]
        public int VenueId { get; set; }

        [ForeignKey("VenueId")]
        public Venue? Venue { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Booking Date")]
        public DateTime BookingDate { get; set; }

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

        [Display(Name = "Booking Reference")]
        public string BookingReference { get; set; } = string.Empty;
    }
}
