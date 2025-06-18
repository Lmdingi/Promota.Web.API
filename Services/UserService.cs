using Azure.Core;
using DataAccess.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using Services.Interfaces;
using Services.Models;
using Services.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<string?> GetUserIdByIdentityIdAsync(string identityId)
        {
            var userId = await _userRepository.GetUserIdByIdentityIdAsync(identityId);

            return userId;
        }
        public string GetUserIdFromRefreshTokenByRequest(HttpRequest request)
        {
            var refreshToken = GetRefreshtokenFromRequest(request);

            if (refreshToken == null)
            {
                return null;
            }

            
            return refreshToken.UserId;
        }

        public RefreshToken? GetRefreshtokenFromRequest(HttpRequest request)
        {
            var encryptedRefreshToken = request.Cookies["refreshtoken"];

            var refreshToken = AesEncryptionHelper.Decrypt<RefreshToken>(encryptedRefreshToken);

            return refreshToken;
        }
    }
}
