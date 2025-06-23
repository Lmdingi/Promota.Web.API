using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Services.Interfaces;
using Services.Models;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace Services
{
    public class EmailService : IEmailService
    {
        private readonly IOptions<SmtpSettings> _smtpSettings;
        private readonly UserManager<IdentityUser> _userManager;

        public EmailService(IOptions<SmtpSettings> smtpSettings, UserManager<IdentityUser> userManager)
        {
            _smtpSettings = smtpSettings;
            _userManager = userManager;
        }
        public async Task SendEmailAsync(Email email)
        {
            var message = new MailMessage(_smtpSettings.Value.User, email.To, email.Subject, email.Body);

            using (var emailClient = new SmtpClient(_smtpSettings.Value.Host, _smtpSettings.Value.Port))
            {
                emailClient.Credentials = new NetworkCredential(_smtpSettings.Value.User, _smtpSettings.Value.Password);
                emailClient.EnableSsl = true;

                await emailClient.SendMailAsync(message);
            }
        }
    }
}
