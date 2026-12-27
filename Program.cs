using EF4.Entites;
using Microsoft.EntityFrameworkCore;
using EF4.Data;

namespace EF4
{
    //Assignment
    internal class Program
    {
        static void Main(string[] args)
        {
            var options = new DbContextOptionsBuilder<EventHubDbContext>()
          .UseSqlServer("Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True;")
             .Options;

            using var context = new EventHubDbContext(options);
            await context.Database.EnsureCreatedAsync();

            var organizer = new Organizer
            {
                Name = "Ahmed Ali",
                CompanyName = "Cairo Tech",
                IsVerified = true,
                Profile = new OrganizerProfile
                {
                    Bio = "Tech events organizer",
                    WebsiteUrl = "https://cairotech.example.com"
                },
                Events = new List<Event>
    {
        new()
        {
            Title = ".NET Summit",
            Description = "Annual C# and EF Core meetup",
            StartDate = DateTime.UtcNow.AddDays(14),
            MaxAttendees = 200
        }
    }
            };

            var attendee = new Attendee
            {
                FullName = "Sara Hassan",
                Email = "sara@example.com",
                Street = "15 Tahrir St",
                City = "Cairo",
                Country = "Egypt",
                PostalCode = "11511",
                Badge = new Badge
                {
                    BadgeNumber = "BDG-001",
                    IssuedDate = DateTime.UtcNow,
                    Tier = BadgeTier.VIP
                }
            };

            context.Organizers.Add(organizer);
            context.Attendees.Add(attendee);
            await context.SaveChangesAsync();

            Console.WriteLine(attendee.FullAddress);
        }
    }
}
