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
        public string Id { get; set; }
        public string IdentityUserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public bool AcceptTerms { get; set; }
        public string? Bio { get; set; }

        // Foreign key for location
        public string? LocationId { get; set; }
        public Location? Location { get; set; }

        // Foreign key for media
        public string? MediaId { get; set; }
        public Media? Media { get; set; }
    }
}
