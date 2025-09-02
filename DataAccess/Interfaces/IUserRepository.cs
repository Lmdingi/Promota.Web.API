using DataAccess.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> AddUserAsync(User userEntity);
        Task<bool> AddUserByIdentityUserIdAsync(string IdentityUserId);
        //Task<string> GetCreatorIdByEventIdAsync(string eventId);
        Task<string> GetIdentityUserIdByUserId(string userId);
        Task<User?> GetUserByIdentityIdAsync(string identityId);
        Task<User?> GetUserByUserId(string creatorId);
        Task<bool> UpdateUserProfileAsync(User profile);
    }
}
