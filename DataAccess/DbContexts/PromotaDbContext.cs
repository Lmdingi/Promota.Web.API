using DataAccess.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DbContexts
{
    public class PromotaDbContext: DbContext
    {
        // props
        public DbSet<EventInformationDomain> EventInformation { get; set; }

        // fields

        // ctors
        public PromotaDbContext(DbContextOptions<PromotaDbContext> options) : base(options)
        {
            
        }

        // methods
    }
}
