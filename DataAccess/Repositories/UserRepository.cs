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

        public async Task<User?> GetUserByUserId(string creatorId)
        {
            var user = await _eventDbContext.Users
                .Include(u => u.Media)
                .Include(u => u.Location)
                .FirstOrDefaultAsync(u => u.Id == creatorId);

            if (user == null)
            {
                return null;
            }

            return user;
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

        //public async Task<string> GetCreatorIdByEventIdAsync(string eventId)
        //{
        //    var eventEnity = await _eventDbContext.Events.FirstOrDefaultAsync(e => e.Id == eventId);

        //    if (eventEnity == null)
        //    {
        //        return string.Empty;
        //    }

        //    return eventEnity.CreatorId;
        //}

        public async Task<string> GetIdentityUserIdByUserId(string userId)
        {

            var identityUser = await _eventDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);

            if (identityUser == null)
            {
                return string.Empty;
            }

            return identityUser.IdentityUserId;
        }

        public async Task<User?> GetUserByIdentityIdAsync(string identityUserId)
        {
            var user = await _eventDbContext.Users.FirstOrDefaultAsync(u => u.IdentityUserId == identityUserId);

            if (user == null)
            {
                return null;
            }

            return user;         
        }

        public async Task<bool> AddUserAsync(User user)
        {
            user.Id = Guid.NewGuid().ToString();

            _eventDbContext.Users.Add(user);
            var added = await _eventDbContext.SaveChangesAsync();

            return added > 0;
        }

        async Task<bool> IUserRepository.UpdateUserProfileAsync(User profile)
        {
            _eventDbContext.Users.Update(profile);
            var updated = await _eventDbContext.SaveChangesAsync();

            return updated > 0;
        }
    }
}
