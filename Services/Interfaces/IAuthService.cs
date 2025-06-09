using Microsoft.AspNetCore.Identity;
using Services.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> CreateAsync(RegisterRequestDto registerDto);
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto loginDto);
    }
}
