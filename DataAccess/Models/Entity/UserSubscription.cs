using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.Entity
{
    public class UserSubscription
    {
        public string SubscriberId { get; set; }
        public User Subscriber { get; set; }

        public string SubscribedToId { get; set; }
        public User SubscribedTo { get; set; }

        public DateTime SubscribedAt { get; set; }
    }

}
