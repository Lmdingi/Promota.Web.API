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
    public class EmailRepository : IEmailRepository
    {
        private readonly EventDbContext _eventDbContext;

        public EmailRepository(EventDbContext eventDbContext)
        {
            _eventDbContext = eventDbContext;
        }
        public async Task<bool> CreateEmailTemplateAsync(EmailTemplate emailTemplate)
        {
            emailTemplate.Id = Guid.NewGuid().ToString();
            _eventDbContext.EmailTemplates.Add(emailTemplate);
            var added = await _eventDbContext.SaveChangesAsync();
            return added > 0;
        }

        public async Task<List<EmailTemplate>> GetEmailTemplateAsync()
        {
            var allEmailTemplate = await _eventDbContext.EmailTemplates.ToListAsync();
            return allEmailTemplate;
        }

        public async Task<EmailTemplate> GetEmailTemplateByIdAsync(string id)
        {
            var emailTemplate = await _eventDbContext.EmailTemplates.FirstOrDefaultAsync(e => e.Id == id);

            return emailTemplate;
        }
    }
}
