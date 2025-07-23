using AutoMapper;
using Azure.Core;
using DataAccess.Interfaces;
using DataAccess.Models.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Services.Interfaces;
using Services.Models;
using Services.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAuthRepository _authRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public AuthService(IAuthRepository authRepository, IUserRepository userRepository, UserManager<IdentityUser> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _authRepository = authRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task RegisterAsync(IdentityUser identityUser, string password)
        {
            identityUser.UserName.Trim();
            var identityResult = await _userManager.CreateAsync(identityUser, password);
            if (!identityResult.Succeeded)
            {
                string errorMessages = string.Join("\n- ", identityResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"- {errorMessages}");
            }
        }

        public async Task<string> CreateEmailConfirmationTokenAsync(string userEmail, HttpRequest request)
        {
            var identityUser = await _userManager.FindByEmailAsync(userEmail);

            if (identityUser == null)
            {
                throw new InvalidOperationException("User not found");
            }

            var confirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(identityUser);
            var encodedToken = Uri.EscapeDataString(confirmationToken);

            var confirmationUrl = $"{request.Scheme}://{request.Host}/api/auth/confirmemail?userId={identityUser.Id}&token={encodedToken}";

            return confirmationUrl;
        }

        public async Task<bool> ConfirmEmailAsync(string userId, string confirmationEmailToken)
        {
            var identityUser = await _userManager.FindByIdAsync(userId);

            if (identityUser == null)
            {
                throw new KeyNotFoundException("- User not found.");
            }

            var decodedToken = Uri.UnescapeDataString(confirmationEmailToken);
            var result = await _userManager.ConfirmEmailAsync(identityUser, decodedToken);

            if (!result.Succeeded)
            {
                string errorMessages = string.Join("\n- ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"- {errorMessages}");
            }

            // 🆕 Add 'email_verified' claim
            var existingClaims = await _userManager.GetClaimsAsync(identityUser);
            var alreadyHasClaim = existingClaims.Any(c => c.Type == "email_verified");

            if (!alreadyHasClaim)
            {
                var claimResult = await _userManager.AddClaimAsync(identityUser, new Claim("email_verified", "true"));
                if (!claimResult.Succeeded)
                {
                    string errorMessages = string.Join("\n- ", claimResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to add claim:\n- {errorMessages}");
                }
            }

            return true;
        }


        public async Task<string> LoginAsync(string identifier, string password)
        {
            var identityUser = await _userManager.FindByEmailAsync(identifier);

            if (identityUser == null)
            {
                identityUser = await _userManager.FindByNameAsync(identifier);
            }

            if (identityUser == null)
            {
                throw new KeyNotFoundException("- Invalid username or email.");
            }

            var isValidPassword = await _userManager.CheckPasswordAsync(identityUser,password);

            if (!isValidPassword)
            {
                throw new UnauthorizedAccessException("- Invalid password.");
            }

            var roles = await _userManager.GetRolesAsync(identityUser);
            var user = await _userRepository.GetUserByIdentityIdAsync(identityUser.Id);
            var accessToken = await _authRepository.GenerateJWTToken(identityUser, roles.ToList(), user.Id);

            return accessToken;
        }

        public async Task<string> GenerateRefreshToken(string identifier)
        {
            var identityUser = await _userManager.FindByEmailAsync(identifier);

            if (identityUser == null)
            {
                identityUser = await _userManager.FindByNameAsync(identifier);
            }

            if (identityUser == null)
            {
                identityUser = await _userManager.FindByIdAsync(identifier);
            }

            if (identityUser == null)
            {
                throw new KeyNotFoundException("- Invalid user identifier.");
            }

            await _authRepository.RemoveRefreshTokenByUserIdAsync(identityUser.Id);

            var user = await _userRepository.GetUserByIdentityIdAsync(identityUser.Id);
            var refreshToken = await _authRepository.GenerateRefreshToken(user);

            var refreshTokenDecrypted = AesEncryptionHelper.Encrypt(refreshToken);

            return refreshTokenDecrypted;
        }

        public async Task<bool> LogoutAsync(string? encryptedRefreshToken)
        {
            if (encryptedRefreshToken == null)
            {
                throw new ArgumentException("- Logout failed due to an unexpected error.");
            }

            var refreshTokenModel = AesEncryptionHelper.Decrypt<RefreshTokenModel>(encryptedRefreshToken);
            var refreshToken = _mapper.Map<RefreshToken>(refreshTokenModel);
            var isLogedout = await _authRepository.RemoveRefreshTokenAsync(refreshToken);

            return isLogedout;
        }

        // move this to auth service
        public RefreshTokenModel? GetRefreshtokenFromRequest(HttpRequest request)
        {
            var encryptedRefreshToken = request.Cookies["refreshtoken"];

            var refreshToken = AesEncryptionHelper.Decrypt<RefreshTokenModel>(encryptedRefreshToken);

            return refreshToken;
        }

        public async Task<string> RefreshJwtTokenAsync(RefreshTokenModel refreshTokenModel)
        {
            if (refreshTokenModel == null)
            {
                throw new ArgumentException("- refresh token failed due to an unexpected error.");
            }

            var identityUser = await _userManager.FindByIdAsync(refreshTokenModel.IdentityUserId);
            var roles = await _userManager.GetRolesAsync(identityUser);
            var user = await _userRepository.GetUserByIdentityIdAsync(identityUser.Id);
            var accessToken = await _authRepository.GenerateJWTToken(identityUser, roles.ToList(), user.Id);

            return accessToken;
        }
    }
}
