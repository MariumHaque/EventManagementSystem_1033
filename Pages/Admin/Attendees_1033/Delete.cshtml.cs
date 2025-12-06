using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EventManagementSystem_1033.Data;
using EventManagementSystem_1033.Models;

namespace EventManagementSystem_1033.Pages.Admin.Attendees_1033
{
    public class DeleteModel : PageModel
    {
        private readonly EventManagementSystem_1033.Data.ApplicationDbContext _context;

        public DeleteModel(EventManagementSystem_1033.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public _1033_Attendee _1033_Attendee { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var _1033_attendee = await _context.Attendees_1033.FirstOrDefaultAsync(m => m.Id == id);

            if (_1033_attendee is not null)
            {
                _1033_Attendee = _1033_attendee;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var _1033_attendee = await _context.Attendees_1033.FindAsync(id);
            if (_1033_attendee != null)
            {
                _1033_Attendee = _1033_attendee;
                _context.Attendees_1033.Remove(_1033_Attendee);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
