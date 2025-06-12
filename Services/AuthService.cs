using AutoMapper;
using DataAccess.Interfaces;
using Microsoft.AspNetCore.Identity;
using Services.Interfaces;
using Services.Models;
using Services.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AuthService : IAuthService
    {
        // props

        // fields
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ITokenRepository _tokenRepository;
        private readonly IMapper _mapper;

        // ctors
        public AuthService(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository, IMapper mapper)
        {
            _userManager = userManager;
            _tokenRepository = tokenRepository;
            _mapper = mapper;
        }

        // methods
        public async Task<IdentityResult> CreateAsync(RegisterRequestDto registerDto)
        {
            try
            {
                var identityUser = new IdentityUser
                {
                    UserName = registerDto.UserName,
                    Email = registerDto.Email,
                };

                var identityResult = await _userManager.CreateAsync(identityUser, registerDto.Password);

                if (identityResult.Succeeded)
                {
                    // add roles
                    if (registerDto.Roles != null && registerDto.Roles.Any())
                    {
                        identityResult = await _userManager.AddToRolesAsync(identityUser, registerDto.Roles);
                    }
                }

                return identityResult;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto loginDto)
        {
            try
            {
                var loginResponseDto = new LoginResponseDto();

                var user = await _userManager.FindByEmailAsync(loginDto.Email);

                if (user != null)
                {
                    loginResponseDto.IsValidUser = true;
                    var checkPasswordResult = await _userManager.CheckPasswordAsync(user, loginDto.Password);

                    if (checkPasswordResult)
                    {
                        loginResponseDto.IsValidPassword = true;
                        var roles = await _userManager.GetRolesAsync(user);

                        if(roles != null)
                        {
                            var tokenDomain = await _tokenRepository.CreateJWTToken(user, roles.ToList());
                            tokenDomain.RefreshToken!.Email = user.Email!;

                            //await _tokenRepository.DisableUserTokenByEmail(user.Email!);
                            //_tokenRepository.InsertRefreshToken(tokenDomain.RefreshToken);               

                            loginResponseDto.AccessToken = tokenDomain.AccessToken;
                            loginResponseDto.RefreshToken = tokenDomain.RefreshToken.Token;
                        }  
                    }
                }
                return loginResponseDto;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }            
        }

        public async Task LogoutAsync(string refreshToken)
        {
            try
            {
               await _tokenRepository.DisableUserToken(refreshToken);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                var loginResponseDto = new LoginResponseDto();               

                if (refreshToken != null)
                {
                    var isValid = await _tokenRepository.IsRefreshTokenValid(refreshToken);

                    if (isValid)
                    {
                        loginResponseDto.IsValidToken = true;

                        var user = await _tokenRepository.FindUserByToken(refreshToken);

                        if (user != null)
                        {
                            var roles = await _userManager.GetRolesAsync(user);

                            var tokenDomain = await _tokenRepository.CreateJWTToken(user, roles.ToList());
                            tokenDomain.RefreshToken!.Email = user.Email!;

                            //await _tokenRepository.DisableUserTokenByEmail(user.Email!);
                            //_tokenRepository.InsertRefreshToken(tokenDomain.RefreshToken);

                            loginResponseDto.AccessToken = tokenDomain.AccessToken;
                            loginResponseDto.RefreshToken = tokenDomain.RefreshToken.Token;
                        }                            
                    }
                }

                return loginResponseDto;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
