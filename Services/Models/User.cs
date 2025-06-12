using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;

        //public string FirstName { get; set; } = string.Empty;

        //public string LastName { get; set; } = string.Empty;

        //public string Email { get; set; } = string.Empty;

        //public string PhoneNumber { get; set; } = string.Empty;

        //public string Role { get; set; } = string.Empty;

        //public bool IsActive { get; set; } = true;

        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //public string FullName => $"{FirstName} {LastName}";
    }
}
