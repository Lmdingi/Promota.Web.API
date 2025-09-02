using DataAccess.Models.Entity;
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
        Task<bool> AddUserAsync(UserModel userModel, string email);
        Task<bool> AddUserByEmailAsync(string email);
        Task<UserModel> GetCreatorByIdAsync(string creatorId);
        Task<UserModel> GetUserProfileByUserIdAsync(string userId);
        Task<bool> UpdateUserProfileAsync(UserModel userModel);
    }
}
