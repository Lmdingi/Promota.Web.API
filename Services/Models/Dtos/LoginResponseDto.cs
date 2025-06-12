using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Models.Dtos
{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string? RefreshToken { get; set; } // can use entity for more data
        public bool IsValidUser { get; set; }
        public bool IsValidPassword { get; set; }
        public bool IsValidToken { get; set; }
        public User? User { get; set; }

    }
}
