using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EventManagementSystem_1033.Models;

namespace EventManagementSystem_1033.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<_1033_Event> Events_1033 { get; set; }
        public DbSet<_1033_Venue> Venues_1033 { get; set; }
        public DbSet<_1033_Attendee> Attendees_1033 { get; set; }
    }
}
