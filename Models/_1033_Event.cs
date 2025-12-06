using System;
using System.ComponentModel.DataAnnotations;

namespace EventManagementSystem_1033.Models
{
    public class _1033_Event
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        public bool IsCanceled { get; set; }

        public int VenueId { get; set; }

        public string? Notes { get; set; }
    }
}
