using DataAccess.DbContexts;
using DataAccess.Interfaces;
using DataAccess.Models.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly EventDbContext _eventDbContext;

        public UserRepository(EventDbContext eventDbContext)
        {
            _eventDbContext = eventDbContext;
        }

        public async Task<bool> AddUserByIdentityUserIdAsync(string IdentityUserId)
        {
            var user = new User()
            {
                Id = Guid.NewGuid().ToString(),
                IdentityUserId = IdentityUserId
            };

            _eventDbContext.Users.Add(user);
            var added = await _eventDbContext.SaveChangesAsync();

            return added > 0;
        }

        public async Task<string?> GetIdentityUserIdByUserIdAsync(string userId)
        {
            var user = await _eventDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return null;
            }

            return user.IdentityUserId;
        }

        public async Task<string?> GetUserIdByIdentityUserIdAsync(string identityUserId)
        {
            var user = await _eventDbContext.Users.FirstOrDefaultAsync(u => u.IdentityUserId == identityUserId);

            if (user == null)
            {
                return null;
            }

            return user.Id;         
        }
    }
}
