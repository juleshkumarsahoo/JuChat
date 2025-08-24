using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public class DbInitializer()
    {
        public static async Task SeedData(AppDbContext context)
        {
            if (context.Activities.Any()) return;

            var activities = new List<Activity>
            {
                new Activity
                {
                    Title = "Sample Activity 1",
                    Date = DateTime.Now.AddDays(10),
                    Description = "This is a sample activity description.",
                    Category = "Category1",
                    IsCancelled = false,
                    City = "City1",
                    Venue = "Venue1",
                    Latitude = 40.7128,
                    Longitude = -74.0060
                },
                new Activity
                {
                    Title = "Sample Activity 2",
                    Date = DateTime.Now.AddDays(20),
                    Description = "This is another sample activity description.",
                    Category = "Category2",
                    IsCancelled = false,
                    City = "City2",
                    Venue = "Venue2",
                    Latitude = 34.0522,
                    Longitude = -118.2437
                },
                new Activity 
                {
                    Title = "Future Activity 2",
                    Date = DateTime.Now.AddMonths(2),
                    Description = "Activity 2 months in future",
                    Category = "music",
                    City = "London",
                    Venue = "The O2",
                    Latitude = 51.502936649999995,
                    Longitude = 0.0032029278126681844
                },
                new Activity
                {
                    Title = "Future Activity 3",
                    Date = DateTime.Now.AddMonths(3),
                    Description = "Activity 3 months in future",
                    Category = "drinks",
                    City = "London",
                    Venue = "The Mayflower",
                    Latitude = 51.501778,
                    Longitude = -0.053577
                }
            };

            context.Activities.AddRange(activities);
            await context.SaveChangesAsync();
        }
    }
}
