namespace EventEase.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Admin" or "BookingSpecialist"
        public string FullName { get; set; } = string.Empty;
    }
}
