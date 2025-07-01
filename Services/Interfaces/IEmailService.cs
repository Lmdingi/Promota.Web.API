using Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Services.Interfaces
{
    public interface IEmailService
    {
        Task<bool> CreateEmailTemplateAsync(EmailModel emailModel);
        Task<EmailModel> GenerateWelcomeEmail(string to, string confirmationUrl);
        Task<List<EmailModel>> GetEmailTemplateAsync();
        Task<EmailModel> GetEmailTemplateByIdAsync(string id);
        Task SendEmailAsync(EmailModel email);
    }
}
