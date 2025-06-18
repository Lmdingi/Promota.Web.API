using DataAccess.Models.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DbContexts
{
    public class AuthDbContext : IdentityDbContext
    {
        // props
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        // fields

        // ctors
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
            
        }

        // methods
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var guestRoleId = "d3f29c08-4c65-4e6e-9a13-3b3b4f6f6b5a";
            var readerRoleId = "d9428888-122b-11e1-b85c-61cd3cbb3210";
            var writerRoleId = "5a1c3d12-4a76-4a43-9c93-7b2f19b91aaf";

            var roles = new List<IdentityRole>
            {
                new()
                {
                    Id = guestRoleId,
                    ConcurrencyStamp = guestRoleId,
                    Name = "Guest",
                    NormalizedName = "Guest".ToUpper()
                },

                new()
                {
                    Id = readerRoleId,
                    ConcurrencyStamp = readerRoleId,
                    Name = "Reader",
                    NormalizedName = "Reader".ToUpper()
                },

                new()
                {
                    Id = writerRoleId,
                    ConcurrencyStamp = writerRoleId,
                    Name = "Writer",
                    NormalizedName = "Writer".ToUpper()
                }
            };

            builder.Entity<IdentityRole>().HasData(roles);
            builder.Entity<RefreshToken>()
                .HasOne(rt => rt.IdentityUser)
                .WithMany()
                .HasForeignKey(rt => rt.IdentityUserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
