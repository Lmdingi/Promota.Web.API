using AutoMapper;
using DataAccess.Interfaces;
using DataAccess.Models.Entity;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Services.Interfaces;
using Services.Models;
using Services.Utils;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;

namespace Services
{
    public class EmailService : IEmailService
    {
        private readonly IOptions<SmtpSettings> _smtpSettings;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailRepository _emailRepository;
        private readonly IMapper _mapper;

        public EmailService(IOptions<SmtpSettings> smtpSettings, UserManager<IdentityUser> userManager, IEmailRepository emailRepository, IMapper mapper)
        {
            _smtpSettings = smtpSettings;
            _userManager = userManager;
            _emailRepository = emailRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateEmailTemplateAsync(EmailModel emailModel)
        {
            var emailTemplateEntity = _mapper.Map<EmailTemplate>(emailModel);
            var isCreated = await _emailRepository.CreateEmailTemplateAsync(emailTemplateEntity);

            return isCreated;
        }

        public async Task<EmailModel> GenerateWelcomeEmail(string to, string confirmationUrl)
        {

            var emailTemplate = await GetEmailTemplateByIdAsync(EmailTemplateConstants.WelcomeEmailTemplateId);

            var email = new EmailModel
            {
                To = to,
                Subject = emailTemplate.Subject,
                Body = emailTemplate.Body.Replace("{{confirmationLink}}", confirmationUrl)
            };


            return email;
        }

        public async Task<List<EmailModel>> GetEmailTemplateAsync()
        {
            var emailTemplateEntityList = await _emailRepository.GetEmailTemplateAsync();

            List<EmailModel> emailModels = new List<EmailModel>();
            foreach (var emailTemplateEntity in emailTemplateEntityList)
            {
                var emailModel = _mapper.Map<EmailModel>(emailTemplateEntity);
                emailModels.Add(emailModel);
            }

            return emailModels;
        }

        public async Task<EmailModel> GetEmailTemplateByIdAsync(string id)
        {
            var emailTemplateEntity = await _emailRepository.GetEmailTemplateByIdAsync(id);
            var emailModel = _mapper.Map<EmailModel>(emailTemplateEntity);
            return emailModel;
        }

        public async Task SendEmailAsync(EmailModel email)
        {
            var message = new MailMessage(_smtpSettings.Value.User, email.To)
            {
                Subject = email.Subject,
                Body = email.Body,
                IsBodyHtml = true
            };

            using (var emailClient = new SmtpClient(_smtpSettings.Value.Host, _smtpSettings.Value.Port))
            {
                emailClient.Credentials = new NetworkCredential(_smtpSettings.Value.User, _smtpSettings.Value.Password);
                emailClient.EnableSsl = true;

                await emailClient.SendMailAsync(message);
            }
        }

    }
}
