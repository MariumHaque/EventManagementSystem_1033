using System.ComponentModel.DataAnnotations;

namespace EventManagementSystem_1033.Models
{
    public class _1033_Attendee
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public int EventId { get; set; }

        public bool IsCheckedIn { get; set; }
    }
}
