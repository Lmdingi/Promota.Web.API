using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Models
{
    public class EventModel
    {
        public string? Id { get; set; }
        [Required]
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; }
        public UserModel? Creator { get; set; }
        public string TimeZone { get; set; }
        [Required]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsRomote { get; set; }
        public string? RemoteLink { get; set; }
        public string? PhysicalLocation { get; set; }
        public decimal Price { get; set; }
        public string? Currency { get; set; }
        public string? TicketLink { get; set; }
    }
}
