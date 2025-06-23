using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(IdentityUser identityUser, string password);
        RefreshTokenInformaition? GetRefreshtokenFromRequest(HttpRequest request);
        Task<bool> ConfirmEmailAsync(string userId, string confirmationEmailToken);
        Task<string> CreateEmailConfirmationTokenAsync(string userEmail, HttpRequest request);
        Task<string> LoginAsync(string identifier, string password);
        Task<string> GenerateRefreshToken(string identifier);
        //Task<bool> LogoutAsync(string? encryptedRefreshToken);
        //Task<LoginResponseDto> RefreshTokenAsync(string refreshToken);
    }
}
