using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.Entity
{
    public class RefreshToken
    {
        public Guid Id { get; set; } //
        public required string Token { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime Expires { get; set; }
        public bool Enabled { get; set; }
        public string Email { get; set; } = string.Empty;

        public string? UserId { get; set; } // FK to AspNetUsers.Id
        public IdentityUser? User { get; set; }  // Navigation property
    }
}
