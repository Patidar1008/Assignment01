using Assignment01.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Assignment01.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<AppDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.MigrateAsync();

            string[] roles = { "Organizer", "Attendee" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            const string organizerEmail = "organizer@test.com";
            const string attendeeEmail = "attendee@test.com";
            const string password = "Test123!";

            var organizerUser = await userManager.FindByEmailAsync(organizerEmail);
            if (organizerUser == null)
            {
                organizerUser = new ApplicationUser
                {
                    UserName = organizerEmail,
                    Email = organizerEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(organizerUser, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(organizerUser, "Organizer");
                }
            }

            var attendeeUser = await userManager.FindByEmailAsync(attendeeEmail);
            if (attendeeUser == null)
            {
                attendeeUser = new ApplicationUser
                {
                    UserName = attendeeEmail,
                    Email = attendeeEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(attendeeUser, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(attendeeUser, "Attendee");
                }
            }

            if (!context.Events.Any() && organizerUser != null)
            {
                context.Events.AddRange(
                    new Event
                    {
                        Title = "Tech Conference 2026",
                        Description = "Annual conference for students and professionals.",
                        Date = new DateTime(2026, 4, 20, 10, 0, 0),
                        Location = "Ottawa",
                        BannerImageUrl = "https://images.unsplash.com/photo-1511578314322-379afb476865",
                        OrganizerUserId = organizerUser.Id
                    },
                    new Event
                    {
                        Title = "Career Fair",
                        Description = "Meet employers and build professional connections.",
                        Date = new DateTime(2026, 4, 25, 13, 0, 0),
                        Location = "Toronto",
                        BannerImageUrl = "https://images.unsplash.com/photo-1505373877841-8d25f7d46678",
                        OrganizerUserId = organizerUser.Id
                    }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}