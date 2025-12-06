using EventManagementSystem_1033.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventManagementSystem_1033.Pages.Admin
{
    public class _1033_DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public int EventCount { get; set; }
        public int VenueCount { get; set; }
        public int AttendeeCount { get; set; }

        public _1033_DashboardModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            EventCount = _context.Events_1033.Count();
            VenueCount = _context.Venues_1033.Count();
            AttendeeCount = _context.Attendees_1033.Count();
        }
    }
}
