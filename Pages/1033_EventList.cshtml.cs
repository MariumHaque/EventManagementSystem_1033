using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventManagementSystem_1033.Pages
{
    public class _1033_EventListModel : PageModel
    {
        public List<string> MockEvents { get; set; } = new List<string>();

        public void OnGet()
        {
            MockEvents = new List<string>
            {
                "AI Summit 1033",
                "Tech Expo 2025",
                "Robotics Meetup 1033"
            };
        }
    }
}
