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
            var accessToken = _authRepository.GenerateJWTToken(identityUser, roles.ToList());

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
                throw new KeyNotFoundException("- Invalid username or email.");
            }

            await _authRepository.RemoveRefreshTokenByUserIdAsync(identityUser.Id);

            var user = await _userRepository.GetUserByIdentityUserIdAsync(identityUser.Id);
            var refreshToken = await _authRepository.GenerateRefreshToken(user);

            var refreshTokenDecrypted = AesEncryptionHelper.Encrypt(refreshToken);

            return refreshTokenDecrypted;
        }

        //public async Task<bool> LogoutAsync(string? encryptedRefreshToken)
        //{
        //    if(encryptedRefreshToken == null)
        //    {
        //        throw new ArgumentException("- Logout failed due to an unexpected error.");
        //    }

        //    var refreshToken = AesEncryptionHelper.Decrypt<RefreshTokenInformaition>(encryptedRefreshToken);
        //    var refreshTokenData = _mapper.Map<RefreshTokenData>(refreshToken);
        //    var isLogedout = await _authRepository.RemoveRefreshTokenAsync(refreshTokenData);

        //    return isLogedout;
        //}

        // move this to auth service
        public RefreshTokenInformaition? GetRefreshtokenFromRequest(HttpRequest request)
        {
            var encryptedRefreshToken = request.Cookies["refreshtoken"];

            var refreshToken = AesEncryptionHelper.Decrypt<RefreshTokenInformaition>(encryptedRefreshToken);

            return refreshToken;
        }

        //public async Task<LoginResponseDto> RefreshTokenAsync(string refreshToken)
        //{
        //    try
        //    {
        //        var loginResponseDto = new LoginResponseDto();               

        //        if (refreshToken != null)
        //        {
        //            var isValid = await _tokenRepository.IsRefreshTokenValid(refreshToken);

        //            if (isValid)
        //            {
        //                loginResponseDto.IsValidToken = true;

        //                var user = await _tokenRepository.FindUserByToken(refreshToken);

        //                if (user != null)
        //                {
        //                    var roles = await _userManager.GetRolesAsync(user);

        //                    var tokenDomain = await _tokenRepository.CreateJWTToken(user, roles.ToList());
        //                    tokenDomain.RefreshToken!.Email = user.Email!;

        //                    //await _tokenRepository.DisableUserTokenByEmail(user.Email!);
        //                    //_tokenRepository.InsertRefreshToken(tokenDomain.RefreshToken);

        //                    loginResponseDto.AccessToken = tokenDomain.AccessToken;
        //                    loginResponseDto.RefreshToken = tokenDomain.RefreshToken.Token;
        //                }                            
        //            }
        //        }

        //        return loginResponseDto;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}
    }
}
