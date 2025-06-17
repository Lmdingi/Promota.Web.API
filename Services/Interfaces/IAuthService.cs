using Microsoft.AspNetCore.Identity;
using Services.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> RegisterAsync(RegisterRequestDto registerDto);
        Task<LoginResponseDto> LoginAsync(LoginRequestDto loginDto);
        Task<bool> LogoutAsync(string? encryptedRefreshToken);
        //Task<LoginResponseDto> RefreshTokenAsync(string refreshToken);
    }
}
