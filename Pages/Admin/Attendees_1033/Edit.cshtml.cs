using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventManagementSystem_1033.Data;
using EventManagementSystem_1033.Models;

namespace EventManagementSystem_1033.Pages.Admin.Attendees_1033
{
    public class EditModel : PageModel
    {
        private readonly EventManagementSystem_1033.Data.ApplicationDbContext _context;

        public EditModel(EventManagementSystem_1033.Data.ApplicationDbContext context)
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

            var _1033_attendee =  await _context.Attendees_1033.FirstOrDefaultAsync(m => m.Id == id);
            if (_1033_attendee == null)
            {
                return NotFound();
            }
            _1033_Attendee = _1033_attendee;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(_1033_Attendee).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_1033_AttendeeExists(_1033_Attendee.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool _1033_AttendeeExists(int id)
        {
            return _context.Attendees_1033.Any(e => e.Id == id);
        }
    }
}
