using DataAccess.Models.Entity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interfaces
{
    public interface IAuthRepository
    {
        string GenerateJWTToken(IdentityUser user, List<string> roles);
        Task<RefreshToken> GenerateRefreshToken(User user);
        Task<bool> RemoveRefreshTokenByUserIdAsync(string userId);
        Task<bool> RemoveRefreshTokenAsync(RefreshToken refreshToken);
    }
}
