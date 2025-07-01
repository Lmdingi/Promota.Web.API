using DataAccess.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DbContexts
{
    public class EventDbContext: DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EmailTemplate> EmailTemplates { get; set; }

        public EventDbContext(DbContextOptions<EventDbContext> options) : base(options)
        {
            
        }
    }
}
