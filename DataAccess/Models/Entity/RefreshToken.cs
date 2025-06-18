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
        public string Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string UserId { get; set; }
        public string IdentityUserId { get; set; } // FK to AspNetUsers.Id
        public IdentityUser? IdentityUser { get; set; }  // Navigation property
    }
}
