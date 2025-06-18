using DataAccess.DbContexts;
using DataAccess.Interfaces;
using DataAccess.Models.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        // props

        // fields
        private readonly IConfiguration _configuration;
        private readonly AuthDbContext _authDbContext;
        private readonly UserManager<IdentityUser> _userManager;

        // ctors
        public TokenRepository(IConfiguration configuration, AuthDbContext authDbContext, UserManager<IdentityUser> userManager)
        {
            _configuration = configuration;
            _authDbContext = authDbContext;
            _userManager = userManager;
        }

        // methods
        public string GenerateJWTToken(IdentityUser user, List<string> roles)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.UserName!)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(_configuration["Jwt:Issuer"], _configuration["Jwt:Audience"], claims, expires: DateTime.Now.AddMinutes(15), signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<RefreshToken> GenerateRefreshToken(string identityUserId, string userId)
        {
            await RemoveRefreshTokenByUserIdAsync(identityUserId);

            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid().ToString(),
                IdentityUserId = identityUserId, 
                UserId = userId,
                CreatedAt = DateTime.Now,
                ExpiresAt = DateTime.Now.AddMonths(1),
            };
            
            _authDbContext.RefreshTokens.Add(refreshToken);
            await _authDbContext.SaveChangesAsync();

            return refreshToken;
        }

        public async Task<bool> RemoveRefreshTokenAsync(RefreshToken refreshToken)
        {
            _authDbContext.RefreshTokens.Remove(refreshToken);
            var isRemoved =  await _authDbContext.SaveChangesAsync();

            return isRemoved > 0;
        }

        public async Task<bool> RemoveRefreshTokenByUserIdAsync(string userId)
        {
            var refreshToken = await _authDbContext.RefreshTokens.FirstOrDefaultAsync(r => r.UserId == userId);

            if (refreshToken != null)
            {
                _authDbContext.RefreshTokens.Remove(refreshToken);
                var isRemoved = await _authDbContext.SaveChangesAsync();

                return isRemoved > 0;
            }

            return false;            
        }

        //public bool InsertRefreshToken(RefreshToken refreshToken)
        //{
        //     _authDbContext.RefreshTokens.Add(refreshToken);
        //    var result = _authDbContext.SaveChanges();

        //    return result > 0;
        //}

        //public async Task<bool> DisableUserTokenByEmail(string email)
        //{
        //    var refreshToken = await _authDbContext.RefreshTokens.FirstOrDefaultAsync(r => r.Email == email);

        //    if (refreshToken == null)
        //    {
        //        return false;
        //    }

        //    refreshToken.Enabled = false;
        //    await _authDbContext.SaveChangesAsync();

        //    return true;
        //}

        //public async Task<bool> DisableUserToken(string token)
        //{
        //    var refreshToken = await _authDbContext.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token);

        //    if (refreshToken == null)
        //    {
        //        return false;
        //    }

        //    refreshToken.Enabled = false;
        //    await _authDbContext.SaveChangesAsync();

        //    return true;
        //}

        //public async Task<bool> IsRefreshTokenValid(string token)
        //{
        //    var refreshToken = await _authDbContext.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token && r.Expires > DateTime.Now);

        //    if (refreshToken == null)
        //    {
        //        return false;
        //    }

        //    return true;
        //}

        //public async Task<IdentityUser?> FindUserByToken(string token)
        //{
        //    var refreshToken = await _authDbContext.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token);

        //    if (refreshToken == null)
        //    {
        //        return null;
        //    }

        //    var identityUser = await _userManager.FindByEmailAsync(refreshToken.Email);

        //    return identityUser;
        //}

        //public async Task<bool> RemoveTokenAsync(RefreshToken refreshToken)
        //{
        //    _authDbContext.RefreshTokens.Remove(refreshToken);
        //    var resulst = await _authDbContext.SaveChangesAsync();      

        //    return resulst > 0;
        //}
    }
}
