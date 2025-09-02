using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        public DateTime CreatedAt { get; set; }
        public string CreatorId { get; set; }
        public User Creator { get; set; }
        public string TimeZone { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal Price { get; set; }
        public string? Currency { get; set; }
        public string? TicketLink { get; set; }

        public string Category { get; set; }
        public List<string> Keywords { get; set; }

        public bool AllowComments { get; set; }
        public bool AllowChats { get; set; }
        public string? DescriptionHtml { get; set; }

        // NEW Foreign Key & Navigation Props
        public string? LocationId { get; set; }
        public Location? Location { get; set; }

        public string? MediaId { get; set; }
        public Media? Media { get; set; }
    }

}
