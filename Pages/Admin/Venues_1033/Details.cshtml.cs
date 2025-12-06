using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EventManagementSystem_1033.Data;
using EventManagementSystem_1033.Models;

namespace EventManagementSystem_1033.Pages.Admin.Venues_1033
{
    public class DetailsModel : PageModel
    {
        private readonly EventManagementSystem_1033.Data.ApplicationDbContext _context;

        public DetailsModel(EventManagementSystem_1033.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public _1033_Venue _1033_Venue { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var _1033_venue = await _context.Venues_1033.FirstOrDefaultAsync(m => m.Id == id);

            if (_1033_venue is not null)
            {
                _1033_Venue = _1033_venue;

                return Page();
            }

            return NotFound();
        }
    }
}
