using DataAccess.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interfaces
{
    public interface IEmailRepository
    {
        Task<bool> CreateEmailTemplateAsync(EmailTemplate emailModel);
        Task<List<EmailTemplate>> GetEmailTemplateAsync();
        Task<EmailTemplate> GetEmailTemplateByIdAsync(string id);
    }
}
