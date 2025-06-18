using DataAccess.DbContexts;
using DataAccess.Interfaces;
using DataAccess.Models.Entity;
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

        public async Task<bool> AddUserAsync(string IdentityUserId)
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

        public async Task<string?> GetUserIdByIdentityIdAsync(string identityUserId)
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
