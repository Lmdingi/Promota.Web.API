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
        Task<string> GenerateJWTToken(IdentityUser identityUser, List<string> roles, string userId);
        Task<RefreshToken> GenerateRefreshToken(User user);
        Task<bool> RemoveRefreshTokenByUserIdAsync(string userId);
        Task<bool> RemoveRefreshTokenAsync(RefreshToken refreshToken);
    }
}
