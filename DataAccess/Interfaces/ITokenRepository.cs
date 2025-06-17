using DataAccess.Models.Domain;
using DataAccess.Models.Entity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interfaces
{
    public interface ITokenRepository
    {
        string GenerateJWTToken(IdentityUser user, List<string> roles);
        Task<RefreshToken> GenerateRefreshToken(string userId);
        Task<bool> RemoveRefreshTokenByUserIdAsync(string userId);
        //public bool InsertRefreshToken(RefreshToken refreshToken);
        //Task<bool> DisableUserTokenByEmail(string email);
        //Task<bool> DisableUserToken(string token);
        //Task<bool> IsRefreshTokenValid(string token);
        //Task<IdentityUser?> FindUserByToken(string token);
        //Task<bool> RemoveTokenAsync(RefreshToken refreshToken);

    }
}
