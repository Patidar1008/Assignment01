using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Assignment01.Models;

namespace Assignment01.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<AppDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            await context.Database.MigrateAsync();

            string[] roles = { "Organizer", "Attendee" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            string organizerEmail = "organizer@test.com";
            string attendeeEmail = "attendee@test.com";
            string password = "Password1!";

            var organizerUser = await userManager.FindByEmailAsync(organizerEmail);
            if (organizerUser == null)
            {
                organizerUser = new IdentityUser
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
            else if (!await userManager.IsInRoleAsync(organizerUser, "Organizer"))
            {
                await userManager.AddToRoleAsync(organizerUser, "Organizer");
            }

            var attendeeUser = await userManager.FindByEmailAsync(attendeeEmail);
            if (attendeeUser == null)
            {
                attendeeUser = new IdentityUser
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
            else if (!await userManager.IsInRoleAsync(attendeeUser, "Attendee"))
            {
                await userManager.AddToRoleAsync(attendeeUser, "Attendee");
            }

            if (!context.Events.Any())
            {
                context.Events.AddRange(
                    new Event
                    {
                        Title = "Tech Conference 2026",
                        Description = "Annual conference for software developers.",
                        Date = new DateTime(2026, 4, 15),
                        Location = "Ottawa"
                    },
                    new Event
                    {
                        Title = "Career Fair",
                        Description = "Meet employers and explore job opportunities.",
                        Date = new DateTime(2026, 5, 10),
                        Location = "Toronto"
                    }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}