using AutoMapper;
using DataAccess.Interfaces;
using Microsoft.AspNetCore.Identity;
using Services.Interfaces;
using Services.Models;
using Services.Models.Dtos;
using Services.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RefreshTokenData = DataAccess.Models.Entity.RefreshToken;

namespace Services
{
    public class AuthService : IAuthService
    {
        // props

        // fields
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ITokenRepository _tokenRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        // ctors
        public AuthService(
            UserManager<IdentityUser> userManager, 
            ITokenRepository tokenRepository, IUserRepository userRepository, 
            IMapper mapper
            )
        {
            _userManager = userManager;
            _tokenRepository = tokenRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        // methods
        public async Task<LoginResponseDto> RegisterAsync(RegisterRequestDto registerDto)
        {
            var loginResponseDto = new LoginResponseDto();
            var identityUser = new IdentityUser
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
            };
            
            var identityResult = await _userManager.CreateAsync(identityUser, registerDto.Password);
            if (!identityResult.Succeeded)
            {
                string errorMessages = string.Join("\n- ", identityResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"- {errorMessages}");
            }

            identityResult = await _userManager.AddToRoleAsync(identityUser, "Guest");
            await _userRepository.AddUserAsync(identityUser.Id);

            loginResponseDto = await LoginAsync(new LoginRequestDto()
            {
                Email = registerDto.Email,
                Password = registerDto.Password,
            });

            return loginResponseDto;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto loginDto)
        { 
            var loginResponseDto = new LoginResponseDto();

            var identityUser = await _userManager.FindByEmailAsync(loginDto.Email);
            if (identityUser == null)
            {
                throw new KeyNotFoundException("- User with the specified email was not found.");
            }
            
            var isValidPassword = await _userManager.CheckPasswordAsync(identityUser, loginDto.Password);
            if (!isValidPassword)
            {
                throw new UnauthorizedAccessException("- Invalid password.");
            }          
            
            var roles = await _userManager.GetRolesAsync(identityUser);  
            loginResponseDto.AccessToken = _tokenRepository.GenerateJWTToken(identityUser, roles.ToList());

            var userId = await _userRepository.GetUserIdByIdentityIdAsync(identityUser.Id);
            var refreshToken = await _tokenRepository.GenerateRefreshToken(identityUser.Id, userId);

            loginResponseDto.RefreshToken = AesEncryptionHelper.Encrypt(refreshToken);
                        
            return loginResponseDto;   
        }

        public async Task<bool> LogoutAsync(string? encryptedRefreshToken)
        {
            if(encryptedRefreshToken == null)
            {
                throw new ArgumentException("- Logout failed due to an unexpected error.");
            }

            var refreshToken = AesEncryptionHelper.Decrypt<RefreshToken>(encryptedRefreshToken);
            var refreshTokenData = _mapper.Map<RefreshTokenData>(refreshToken);
            var isLogedout = await _tokenRepository.RemoveRefreshTokenAsync(refreshTokenData);

            return isLogedout;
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
