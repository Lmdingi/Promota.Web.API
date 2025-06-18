using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.Entity
{
    public class Event
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public DateTime EventDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Location { get; set; }
        public decimal Price { get; set; }

        public ICollection<User> Attendees { get; set; } = new List<User>();

        public string CreatorId { get; set; }
        public User Creator { get; set; }
    }
}
