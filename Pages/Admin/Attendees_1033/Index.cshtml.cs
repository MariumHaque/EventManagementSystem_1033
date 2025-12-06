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
    public class IndexModel : PageModel
    {
        private readonly EventManagementSystem_1033.Data.ApplicationDbContext _context;

        public IndexModel(EventManagementSystem_1033.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<_1033_Attendee> _1033_Attendee { get;set; } = default!;

        public async Task OnGetAsync()
        {
            _1033_Attendee = await _context.Attendees_1033.ToListAsync();
        }
    }
}
