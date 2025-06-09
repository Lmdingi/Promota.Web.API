using DataAccess.Interfaces;
using Microsoft.AspNetCore.Identity;
using Services.Dtos;
using Services.Interfaces;
using System;
using System.Collections.Generic;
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

        // ctors
        public AuthService(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository)
        {
            _userManager = userManager;
            _tokenRepository = tokenRepository;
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

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto loginDto)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(loginDto.Email);

                if (user != null)
                {
                    var checkPasswordResult = await _userManager.CheckPasswordAsync(user, loginDto.Password);

                    if (checkPasswordResult)
                    {
                        // create token
                        var roles = await _userManager.GetRolesAsync(user);

                        if(roles != null)
                        {
                            var jwtToken = _tokenRepository.CreateJWTToken(user, roles.ToList());

                            var response = new LoginResponseDto
                            {
                                JwtToken = jwtToken,
                            };

                            return response;
                        }  
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }            
        }
    }
}
