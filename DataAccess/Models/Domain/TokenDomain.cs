using DataAccess.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.Domain
{
    public class TokenDomain
    {
        public string AccessToken { get; set; } = string.Empty;
        public RefreshToken? RefreshToken { get; set; }
    }
}
