using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EventManagementSystem_1033.Data;
using EventManagementSystem_1033.Models;

namespace EventManagementSystem_1033.Pages.Admin.Attendees_1033
{
    public class CreateModel : PageModel
    {
        private readonly EventManagementSystem_1033.Data.ApplicationDbContext _context;

        public CreateModel(EventManagementSystem_1033.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public _1033_Attendee _1033_Attendee { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attendees_1033.Add(_1033_Attendee);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
