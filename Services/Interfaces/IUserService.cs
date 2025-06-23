using Microsoft.AspNetCore.Http;
using Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IUserService
    {
        Task<bool> AddUserByEmailAsync(string email);
        Task<string?> GetUserIdByIdentityIdAsync(string identityId);
        Task<UserInfomation> GetUserInformationByUserIdAsync(string userId);
    }
}
