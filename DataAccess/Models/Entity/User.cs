using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.Entity
{
    public class User
    {
        public string Id { get; set; } // Local ID (can mirror IdentityUserId or be separate)

        public string IdentityUserId { get; set; } // Reference to AuthDb.IdentityUser.Id

        public ICollection<Event> CreatedEvents { get; set; } = new List<Event>();
        public ICollection<Event> AttendingEvents { get; set; } = new List<Event>();

        public ICollection<UserRating> RatingsGiven { get; set; } = new List<UserRating>();
        public ICollection<UserRating> RatingsReceived { get; set; } = new List<UserRating>();

        public ICollection<UserSubscription> SubscriptionsGiven { get; set; } = new List<UserSubscription>();
        public ICollection<UserSubscription> SubscriptionsReceived { get; set; } = new List<UserSubscription>();
    }

}
