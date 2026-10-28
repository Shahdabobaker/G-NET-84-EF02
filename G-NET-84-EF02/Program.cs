using G_NET_84_EF02.Data;
using G_NET_84_EF02.Entities;

#region Question: EventHub Case Study
using var context = new EventHubContext();

var organizer = new Organizer
{
    Name = "Ahmed Ali",
    CompanyName = "Tech Events Co.",
    IsVerified = true,
    Profile = new OrganizerProfile
    {
        Biography = "Event organizer since 2015",
        WebsiteUrl = "https://techevents.com",
        LogoUrl = "logo.png"
    },
    Events = new List<Event>
    {
        new Event
        {
            Title = "EF Core Workshop",
            Description = "Hands-on workshop about EF Core",
            StartDate = DateTime.Now.AddDays(10),
            MaxAttendees = 100
        }
    }
};

var attendee = new Attendee
{
    FullName = "Sara Mohamed",
    Email = "sara@mail.com",
    Street = "10 Tahrir St",
    City = "Cairo",
    Country = "Egypt",
    PostalCode = "11511",
    Badge = new Badge
    {
        BadgeNumber = "BDG-0001",
        IssuedDate = DateTime.Now,
        Tier = BadgeTier.VIP
    }
};

context.Organizers.Add(organizer);
context.Attendees.Add(attendee);
context.SaveChanges();

Console.WriteLine("Saved successfully!");
Console.WriteLine($"Attendee address: {attendee.FullAddress}");
#endregion