using Microsoft.EntityFrameworkCore;
using Assignment01.Models;

namespace Assignment01.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            context.Database.Migrate();

            if (context.Events.Any())
            {
                return;
            }

            var events = new List<Event>
            {
                new Event
                {
                    Title = "Career Fair",
                    Description = "Meet employers and explore career opportunities.",
                    Date = new DateTime(2026, 2, 1),
                    Location = "Gym",
                    BannerUrl = ""
                },
                new Event
                {
                    Title = "Tech Talk",
                    Description = "A session on new technology trends.",
                    Date = new DateTime(2026, 2, 8),
                    Location = "Auditorium",
                    BannerUrl = ""
                },
                new Event
                {
                    Title = "Hack Night",
                    Description = "Students collaborate on coding projects.",
                    Date = new DateTime(2026, 2, 15),
                    Location = "Library",
                    BannerUrl = ""
                }
            };

            context.Events.AddRange(events);
            context.SaveChanges();

            var attendees = new List<Attendee>
            {
                new Attendee { Name = "Alice", Email = "alice@example.com", EventId = events[0].Id },
                new Attendee { Name = "Bob", Email = "bob@example.com", EventId = events[0].Id },

                new Attendee { Name = "Charlie", Email = "charlie@example.com", EventId = events[1].Id },
                new Attendee { Name = "David", Email = "david@example.com", EventId = events[1].Id },

                new Attendee { Name = "Emma", Email = "emma@example.com", EventId = events[2].Id },
                new Attendee { Name = "Frank", Email = "frank@example.com", EventId = events[2].Id }
            };

            context.Attendees.AddRange(attendees);
            context.SaveChanges();
        }
    }
}