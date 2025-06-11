using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.Domain
{
    public class RefreshTokenDomain
    {
        public required string Token { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime Expires { get; set; }
        public bool Enabled { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}
