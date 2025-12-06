using System.ComponentModel.DataAnnotations;

namespace EventManagementSystem_1033.Models
{
    public class _1033_Venue
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        public int Capacity { get; set; }
    }
}
