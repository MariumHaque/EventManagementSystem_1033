using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventManagementSystem_1033.Pages.Admin
{
    public class _1033_UserManagementModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public IList<IdentityUser> Users { get; set; } = new List<IdentityUser>();

        public _1033_UserManagementModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public void OnGet()
        {
            Users = _userManager.Users.ToList();
        }
    }
}
