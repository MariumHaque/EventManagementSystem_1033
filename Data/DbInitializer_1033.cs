using System;
using System.Linq;
using EventManagementSystem_1033.Models;

namespace EventManagementSystem_1033.Data
{
    public static class DbInitializer_1033
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (!context.Venues_1033.Any())
            {
                context.Venues_1033.AddRange(
                    new _1033_Venue { Name = "Digital Innovation Lab", Location = "4th Floor, ICT Block", Capacity = 60 },
                    new _1033_Venue { Name = "Business Seminar Hall", Location = "Commerce Block", Capacity = 150 },
                    new _1033_Venue { Name = "Media Studio Room", Location = "Studio Building", Capacity = 40 },
                    new _1033_Venue { Name = "Robotics Arena", Location = "Tech Park", Capacity = 120 },
                    new _1033_Venue { Name = "Language Training Center", Location = "New Annex", Capacity = 75 }
                );
                context.SaveChanges();
            }

            if (!context.Events_1033.Any())
            {
                context.Events_1033.AddRange(
                    new _1033_Event { Title = "AI Bootcamp 2025", Date = DateTime.Now.AddDays(1), IsCanceled = false, VenueId = 1, Notes = "Hands-on AI Lab" },
                    new _1033_Event { Title = "Digital Marketing Expo", Date = DateTime.Now.AddDays(3), IsCanceled = false, VenueId = 2, Notes = "Industry Experts" },
                    new _1033_Event { Title = "Photo & Film Workshop", Date = DateTime.Now.AddDays(5), IsCanceled = false, VenueId = 3, Notes = "Studio Lighting" },
                    new _1033_Event { Title = "Robotics Championship", Date = DateTime.Now.AddDays(7), IsCanceled = false, VenueId = 4, Notes = "Inter-University" },
                    new _1033_Event { Title = "English Speaking Contest", Date = DateTime.Now.AddDays(9), IsCanceled = false, VenueId = 5, Notes = "Public Speech" }
                );
                context.SaveChanges();
            }

            if (!context.Attendees_1033.Any())
            {
                context.Attendees_1033.AddRange(
                    new _1033_Attendee { FullName = "Arif Hasan", Email = "arif1033@example.com", EventId = 1, IsCheckedIn = true },
                    new _1033_Attendee { FullName = "Mehnaz Mim", Email = "meh1033@example.com", EventId = 2, IsCheckedIn = false },
                    new _1033_Attendee { FullName = "Tanvir Rahman", Email = "tanvir1033@example.com", EventId = 3, IsCheckedIn = true },
                    new _1033_Attendee { FullName = "Farhana Akter", Email = "farhana1033@example.com", EventId = 4, IsCheckedIn = false },
                    new _1033_Attendee { FullName = "Sakibul Islam", Email = "sakib1033@example.com", EventId = 5, IsCheckedIn = true }
                );
                context.SaveChanges();
            }
        }
    }
}
